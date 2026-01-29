using System.ComponentModel.DataAnnotations;

namespace Galeria.App.Models.DTOs
{
    public class PadronDto
    {
        public int PadronId { get; set; }
        
        // Identificación
        public int? Reg { get; set; }
        public string Puesto { get; set; } = string.Empty;
        public int? PisoId { get; set; }
        public string? PisoNombre { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string? DNI { get; set; }
        public string? RUC { get; set; }
        public string? NumeroCarnet { get; set; }
        public string? NumeroPartida { get; set; }
        public string? RepresentanteLegal { get; set; }
        
        // Ubicación y Contacto
        public string? Direccion { get; set; }
        public string? Telefono { get; set; }
        public string? Celular { get; set; }
        public string? Fax { get; set; }
        public string? Email { get; set; }
        public int? Orden { get; set; }
        public string? OrdenPuesto { get; set; }
        
        // Montos Financieros
        public decimal? MontoTotal { get; set; }
        public decimal? MontoBase { get; set; }
        public decimal? MontoArbitrios { get; set; }
        public decimal MontoAlquiler { get; set; }
        public decimal? PagoMensual { get; set; }
        public decimal? Arbitrio { get; set; }
        public decimal? Varios { get; set; }
        public decimal? Diferencia { get; set; }
        
        // Fechas y Periodos
        public DateTime? FechaInicio { get; set; }
        public DateTime? FechaFin { get; set; }
        public decimal? NumeroMeses { get; set; }
        public DateTime? FechaInicioMes { get; set; }
        public string? Mes { get; set; }
        public int? Anno { get; set; }
        
        // Servicios - Luz
        public decimal? Luz { get; set; }
        public decimal? LecturaAnterior { get; set; }
        public decimal? LecturaActual { get; set; }
        public decimal? Consumo { get; set; }
        public string? MarcaLuz { get; set; }
        public string? ReciboLuz { get; set; }
        public decimal? LecturaAnterior1 { get; set; }
        public decimal? LecturaActual1 { get; set; }
        
        // Servicios - Agua
        public decimal? ConsumoAgua { get; set; }
        
        // Control Financiero
        public decimal? CargoFijo { get; set; }
        public decimal? Redondeo { get; set; }
        public decimal? TotalFactura { get; set; }
        public string? CancelaAlquiler { get; set; }
        public string? CancelaMantenimiento { get; set; }
        
        // Estado y Control
        public decimal? Metraje { get; set; }
        public string? Marca { get; set; }
        public string? Activo { get; set; }
        public string? Situacion { get; set; }
        public string? Moneda { get; set; }
        public string? Libre { get; set; }
        public string? Upe { get; set; }
        
        // Observaciones
        public string? Observaciones { get; set; }
        public string? Observaciones1 { get; set; }
        
        // Sistema
        public bool Estado { get; set; }
        public int EmpresaId { get; set; }
        public DateTime FechaCreacion { get; set; }
        public DateTime? FechaModificacion { get; set; }
    }

    public class CreatePadronDto
    {
        [Required(ErrorMessage = "El puesto es requerido")]
        [StringLength(20)]
        public string Puesto { get; set; } = string.Empty;

        public int? PisoId { get; set; }

        [Required(ErrorMessage = "El nombre es requerido")]
        [StringLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [StringLength(15)]
        public string? DNI { get; set; }

        [StringLength(11)]
        public string? RUC { get; set; }

        [StringLength(15)]
        public string? NumeroCarnet { get; set; }

        [StringLength(15)]
        public string? NumeroPartida { get; set; }

        [StringLength(50)]
        public string? RepresentanteLegal { get; set; }

        [StringLength(200)]
        public string? Direccion { get; set; }

        [StringLength(20)]
        public string? Telefono { get; set; }

        [StringLength(20)]
        public string? Celular { get; set; }

        [StringLength(20)]
        public string? Fax { get; set; }

        [StringLength(100)]
        public string? Email { get; set; }

        public decimal MontoAlquiler { get; set; }

        public decimal? PagoMensual { get; set; }

        public decimal? Arbitrio { get; set; }

        public decimal? Metraje { get; set; }

        public DateTime? FechaInicio { get; set; }

        public DateTime? FechaFin { get; set; }

        [StringLength(20)]
        public string? Situacion { get; set; }

        [StringLength(10)]
        public string? Moneda { get; set; }

        [StringLength(500)]
        public string? Observaciones { get; set; }

        [Required]
        public int EmpresaId { get; set; }
    }

    public class UpdatePadronDto
    {
        [Required(ErrorMessage = "El puesto es requerido")]
        [StringLength(20)]
        public string Puesto { get; set; } = string.Empty;

        public int? PisoId { get; set; }

        [Required(ErrorMessage = "El nombre es requerido")]
        [StringLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [StringLength(15)]
        public string? DNI { get; set; }

        [StringLength(11)]
        public string? RUC { get; set; }

        [StringLength(15)]
        public string? NumeroCarnet { get; set; }

        [StringLength(15)]
        public string? NumeroPartida { get; set; }

        [StringLength(50)]
        public string? RepresentanteLegal { get; set; }

        [StringLength(200)]
        public string? Direccion { get; set; }

        [StringLength(20)]
        public string? Telefono { get; set; }

        [StringLength(20)]
        public string? Celular { get; set; }

        [StringLength(20)]
        public string? Fax { get; set; }

        [StringLength(100)]
        public string? Email { get; set; }

        public decimal MontoAlquiler { get; set; }

        public decimal? PagoMensual { get; set; }

        public decimal? Arbitrio { get; set; }

        public decimal? Metraje { get; set; }

        public DateTime? FechaInicio { get; set; }

        public DateTime? FechaFin { get; set; }

        [StringLength(20)]
        public string? Situacion { get; set; }

        [StringLength(10)]
        public string? Moneda { get; set; }

        [StringLength(500)]
        public string? Observaciones { get; set; }

        public bool Estado { get; set; }

        [Required]
        public int EmpresaId { get; set; }
    }
}
