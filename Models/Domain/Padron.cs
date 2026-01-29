using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Galeria.App.Models.Domain
{
    [Table("Padron")]
    public class Padron
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("PadronId")]
        public int PadronId { get; set; }

        // === Identificación ===
        public int? Reg { get; set; }

        [StringLength(20)]
        public string Puesto { get; set; } = string.Empty;

        public int? PisoId { get; set; }

        [Required]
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

        // === Ubicación y Contacto ===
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

        public int? Orden { get; set; }

        [StringLength(10)]
        public string? OrdenPuesto { get; set; }

        // === Montos Financieros ===
        [Column(TypeName = "decimal(10,2)")]
        public decimal? MontoTotal { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal? MontoBase { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal? MontoArbitrios { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal MontoAlquiler { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal? PagoMensual { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal? Arbitrio { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal? Varios { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal? Diferencia { get; set; }

        // === Fechas y Periodos ===
        public DateTime? FechaInicio { get; set; }

        public DateTime? FechaFin { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal? NumeroMeses { get; set; }

        public DateTime? FechaInicioMes { get; set; }

        [StringLength(10)]
        public string? Mes { get; set; }

        public int? Anno { get; set; }

        // === Servicios - Luz ===
        [Column(TypeName = "decimal(10,2)")]
        public decimal? Luz { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal? LecturaAnterior { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal? LecturaActual { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal? Consumo { get; set; }

        [StringLength(2)]
        public string? MarcaLuz { get; set; }

        [StringLength(10)]
        public string? ReciboLuz { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal? LecturaAnterior1 { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal? LecturaActual1 { get; set; }

        // === Servicios - Agua ===
        [Column(TypeName = "decimal(10,2)")]
        public decimal? ConsumoAgua { get; set; }

        // === Control Financiero ===
        [Column(TypeName = "decimal(10,2)")]
        public decimal? CargoFijo { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal? Redondeo { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal? TotalFactura { get; set; }

        [StringLength(10)]
        public string? CancelaAlquiler { get; set; }

        [StringLength(10)]
        public string? CancelaMantenimiento { get; set; }

        // === Estado y Control ===
        [Column(TypeName = "decimal(10,2)")]
        public decimal? Metraje { get; set; }

        [StringLength(1)]
        public string? Marca { get; set; }

        [StringLength(2)]
        public string? Activo { get; set; }

        [StringLength(20)]
        public string? Situacion { get; set; }

        [StringLength(10)]
        public string? Moneda { get; set; }

        [StringLength(2)]
        public string? Libre { get; set; }

        [StringLength(10)]
        public string? Upe { get; set; }

        // === Observaciones ===
        [StringLength(500)]
        public string? Observaciones { get; set; }

        [StringLength(80)]
        public string? Observaciones1 { get; set; }

        // === Sistema ===
        public bool Estado { get; set; } = true;

        public int EmpresaId { get; set; }

        public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;

        public DateTime? FechaModificacion { get; set; }

        // Relación con Piso
        [ForeignKey("PisoId")]
        public virtual Piso? Piso { get; set; }
    }
}
