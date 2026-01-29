using Galeria.App.Data.Repositories;
using Galeria.App.Models.DTOs;
using Galeria.App.Models.Domain;
using Galeria.App.Services.Interfaces;

namespace Galeria.App.Services
{
    public class PadronReporteService : IPadronReporteService
    {
        private readonly IPadronRepository _padronRepository;
        private readonly ICtaCteRepository _ctaCteRepository;
        private readonly IMovimientoRepository _movimientoRepository;
        private readonly ILogger<PadronReporteService> _logger;

        public PadronReporteService(
            IPadronRepository padronRepository,
            ICtaCteRepository ctaCteRepository,
            IMovimientoRepository movimientoRepository,
            ILogger<PadronReporteService> logger)
        {
            _padronRepository = padronRepository;
            _ctaCteRepository = ctaCteRepository;
            _movimientoRepository = movimientoRepository;
            _logger = logger;
        }

        public async Task<List<PadronReporteDto>> GetReporteAsync(int empresaId, bool mostrarAntiguos = false, bool ocultarCancelados = false, bool verTodos = false)
        {
            try
            {
                var padrones = await _padronRepository.GetByEmpresaAsync(empresaId);
                
                // Filtros exactos de FoxPro: activo<>"N" .and. nombre<>"LIBRE"
                // ORDER BY orden_p (OrdenPuesto)
                var padronesActivos = padrones
                    .Where(p => p.Activo != "N" && p.Nombre?.Trim().ToUpper() != "LIBRE")
                    .OrderBy(p => p.OrdenPuesto ?? p.Puesto)
                    .ToList();
                
                // OPTIMIZACIÓN: Obtener todos los REGs de una vez
                var regs = padronesActivos.Where(p => p.Reg.HasValue).Select(p => p.Reg.Value).Distinct().ToList();
                
                // OPTIMIZACIÓN: Una sola consulta para todas las cuentas corrientes
                var todasLasCuentas = await _ctaCteRepository.GetByEmpresaAsync(empresaId);
                var cuentasPorReg = todasLasCuentas
                    .Where(c => regs.Contains(c.Reg ?? 0))
                    .GroupBy(c => c.Reg ?? 0)
                    .ToDictionary(g => g.Key, g => g.ToList());
                
                // OPTIMIZACIÓN: Una sola consulta para todos los movimientos
                var todosLosMovimientos = await _movimientoRepository.GetByEmpresaAsync(empresaId);
                var movimientosPorReg = todosLosMovimientos
                    .Where(m => regs.Contains(m.Reg ?? 0))
                    .GroupBy(m => m.Reg ?? 0)
                    .ToDictionary(g => g.Key, g => g.ToList());
                
                var reporte = new List<PadronReporteDto>();

                foreach (var padron in padronesActivos)
                {
                    // Filtrar cancelados si es necesario
                    if (ocultarCancelados && padron.Situacion?.Contains("CANCELADO") == true)
                        continue;

                    var dto = new PadronReporteDto
                    {
                        PadronId = padron.PadronId,
                        Puesto = padron.Puesto,
                        OrdenPuesto = padron.OrdenPuesto,
                        Reg = padron.Reg,
                        Nombre = padron.Nombre,
                        Metraje = padron.Metraje,
                        Situacion = padron.Situacion,
                        FechaInicio = padron.FechaInicio,
                        FechaFin = padron.FechaFin,
                        NumeroMeses = padron.NumeroMeses,
                        PagoMensual = padron.PagoMensual
                    };

                    // Calcular TOTALES desde CtaCte
                    if (padron.Reg.HasValue && cuentasPorReg.ContainsKey(padron.Reg.Value))
                    {
                        // Datos básicos del PADRON
                        dto.NumeroMeses = padron.NumeroMeses ?? 0;
                        dto.PagoMensual = padron.PagoMensual ?? 0;
                        
                        // FoxPro: total_S = mensual * meses (en la moneda del contrato)
                        var totalContrato = (dto.PagoMensual ?? 0m) * (dto.NumeroMeses ?? 0m);
                        var esSoles = padron.Moneda?.Contains("SOLE") == true || padron.Moneda == "MN";
                        
                        // Asignar total a la moneda correcta
                        dto.TotalSoles = esSoles ? totalContrato : 0m;
                        dto.TotalDolares = esSoles ? 0m : totalContrato;

                        // Obtener pagos de Movimiento (ya cargados en memoria)
                        var movimientos = movimientosPorReg.ContainsKey(padron.Reg.Value) 
                            ? movimientosPorReg[padron.Reg.Value] 
                            : new List<Movimiento>();
                        
                        var pagosSoles = movimientos
                            .Where(m => (m.Op == "I" || m.Op == "01" || m.Op == "02") && 
                                      (m.Moneda == "MN" || m.Moneda == "SOLES"))
                            .Sum(m => (m.MontoS ?? 0) + (m.MontoD ?? 0));
                        
                        var pagosDolares = movimientos
                            .Where(m => (m.Op == "I" || m.Op == "01" || m.Op == "02") && 
                                      (m.Moneda == "ME" || m.Moneda == "DOLARES"))
                            .Sum(m => (m.MontoS ?? 0) + (m.MontoD ?? 0));
                        
                        dto.ACuenta = pagosSoles + pagosDolares;
                        dto.SaldoSoles = dto.TotalSoles - pagosSoles;
                        dto.SaldoDolares = dto.TotalDolares - pagosDolares;

                        // RATIOS: xr1 = (xacta * meses) / total_S
                        var meses = dto.NumeroMeses ?? 0m;
                        dto.R1 = totalContrato > 0 ? (dto.ACuenta * meses) / totalContrato : 0m;
                        dto.R2 = meses - dto.R1;
                        
                        // R3 = CEILING((HOY - FechaInicio) / 30) - R1
                        if (padron.FechaInicio.HasValue)
                        {
                            var dias = (DateTime.Now - padron.FechaInicio.Value).Days;
                            var mesesTranscurridos = (decimal)Math.Ceiling(dias / 30.0);
                            dto.R3 = mesesTranscurridos - dto.R1;
                            
                            // Si cancelado (ambos saldos <= 0), R3 = 0
                            if (dto.SaldoSoles <= 0 && dto.SaldoDolares <= 0)
                                dto.R3 = 0;
                        }
                        else
                        {
                            dto.R3 = 0;
                        }

                        // SALDOS R3 = R3 * mensual (en la moneda del contrato)
                        dto.SaldoR3Soles = esSoles ? dto.R3 * (dto.PagoMensual ?? 0m) : 0m;
                        dto.SaldoR3Dolares = esSoles ? 0m : dto.R3 * (dto.PagoMensual ?? 0m);
                    }

                    reporte.Add(dto);
                }

                // Aplicar filtros de FoxPro
                var reporteFiltrado = reporte.AsEnumerable();
                
                // FoxPro siempre filtra: periodo > 0 (tienen alguna deuda/período activo)
                // Nota: En FoxPro "periodo" es un campo calculado. Aquí usamos NumeroMeses como equivalente
                reporteFiltrado = reporteFiltrado.Where(r => (r.NumeroMeses ?? 0) > 0);
                
                // Por DEFECTO: estado="SALDO" (solo los que tienen saldo pendiente)
                // Vista "VER TODOS": quita este filtro
                if (!verTodos)
                {
                    // FoxPro: SET FILTER TO estado="SALDO" .and. periodo>0
                    // Consideramos que tiene saldo si SaldoSoles > 0 O SaldoDolares > 0
                    reporteFiltrado = reporteFiltrado.Where(r => r.SaldoSoles > 0 || r.SaldoDolares > 0);
                }

                // Mantener el orden por OrdenPuesto (orden_p en FoxPro)
                // Ya viene ordenado desde línea 36, pero lo reordenamos después de los filtros
                return reporteFiltrado.OrderBy(r => r.OrdenPuesto ?? r.Puesto.ToString()).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating padron report for empresa {EmpresaId}", empresaId);
                throw;
            }
        }

        public Task<PadronReporteTotalesDto> GetTotalesAsync(List<PadronReporteDto> reporte)
        {
            var totales = new PadronReporteTotalesDto
            {
                TotalSoles = reporte.Sum(r => r.TotalSoles),
                TotalDolares = reporte.Sum(r => r.TotalDolares),
                TotalACuenta = reporte.Sum(r => r.ACuenta),
                TotalSaldoSoles = reporte.Sum(r => r.SaldoSoles),
                TotalSaldoDolares = reporte.Sum(r => r.SaldoDolares),
                TotalSaldoR3Soles = reporte.Sum(r => r.SaldoR3Soles),
                TotalSaldoR3Dolares = reporte.Sum(r => r.SaldoR3Dolares)
            };

            return Task.FromResult(totales);
        }
    }
}
