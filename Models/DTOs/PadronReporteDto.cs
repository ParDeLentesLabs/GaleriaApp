namespace Galeria.App.Models.DTOs
{
    public class PadronReporteDto
    {
        // Datos básicos del padrón
        public int PadronId { get; set; }
        public string Puesto { get; set; } = string.Empty;
        public string? OrdenPuesto { get; set; }
        public int? Reg { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public decimal? Metraje { get; set; }
        public string? Situacion { get; set; }
        public DateTime? FechaInicio { get; set; }
        public DateTime? FechaFin { get; set; }
        public decimal? NumeroMeses { get; set; }
        public decimal? PagoMensual { get; set; }

        // TOTALES - Calculados desde CtaCte
        public decimal TotalSoles { get; set; }
        public decimal TotalDolares { get; set; }

        // A CUENTA - Calculados desde Movimiento (pagos realizados)
        public decimal ACuenta { get; set; }

        // SALDOS - Total - ACuenta
        public decimal SaldoSoles { get; set; }
        public decimal SaldoDolares { get; set; }

        // RATIOS - Cálculos progresivos
        public decimal R1 { get; set; }
        public decimal R2 { get; set; }
        public decimal R3 { get; set; }

        // SALDOS R3 - Saldos finales después de R3
        public decimal SaldoR3Soles { get; set; }
        public decimal SaldoR3Dolares { get; set; }
    }

    public class PadronReporteTotalesDto
    {
        public decimal TotalSoles { get; set; }
        public decimal TotalDolares { get; set; }
        public decimal TotalACuenta { get; set; }
        public decimal TotalSaldoSoles { get; set; }
        public decimal TotalSaldoDolares { get; set; }
        public decimal TotalSaldoR3Soles { get; set; }
        public decimal TotalSaldoR3Dolares { get; set; }
    }
}
