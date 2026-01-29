using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Galeria.App.Models.Domain
{
    [Table("Movimiento")]
    public class Movimiento
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int MovimientoId { get; set; }

        // Identificación
        [StringLength(20)]
        public string? Documento { get; set; }

        [StringLength(20)]
        public string? Recibo { get; set; }

        public DateTime? Fecha { get; set; }

        [StringLength(2)]
        public string? Op { get; set; }

        // Persona/Afiliado
        [StringLength(11)]
        public string? DNI { get; set; }

        [StringLength(40)]
        public string? Afiliado { get; set; }

        [StringLength(11)]
        public string? RUC { get; set; }

        [StringLength(60)]
        public string? RL { get; set; }

        // Concepto
        [StringLength(50)]
        public string? Concepto { get; set; }

        [StringLength(10)]
        public string? CCodigo { get; set; }

        [StringLength(20)]
        public string? Codigo { get; set; }

        [StringLength(60)]
        public string? Obs { get; set; }

        // Montos
        [Column(TypeName = "decimal(8,2)")]
        public decimal? MontoS { get; set; }

        [Column(TypeName = "decimal(8,2)")]
        public decimal? MontoD { get; set; }

        [Column(TypeName = "decimal(6,2)")]
        public decimal? Dolar { get; set; }

        [Column(TypeName = "decimal(11,2)")]
        public decimal? Soles { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal? MSoles { get; set; }

        // Periodo
        [StringLength(2)]
        public string? Mes { get; set; }

        public int? Anno { get; set; }

        // Tipo de cambio
        [Column(TypeName = "decimal(10,3)")]
        public decimal? TC { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal? T_C { get; set; }

        [StringLength(10)]
        public string? Moneda { get; set; }

        // Fechas adicionales
        public DateTime? FechaMod { get; set; }

        public DateTime? FechaAnu { get; set; }

        public DateTime? FechaCon { get; set; }

        [StringLength(10)]
        public string? HoraCon { get; set; }

        public DateTime? FechaVen1 { get; set; }

        // Datos relacionados
        [StringLength(20)]
        public string? Serie { get; set; }

        public int? Reg { get; set; }

        [StringLength(20)]
        public string? Grupo { get; set; }

        [StringLength(10)]
        public string? Piso { get; set; }

        public DateTime? FInicio { get; set; }

        public DateTime? FFinal { get; set; }

        // Usuario y negocio
        [StringLength(30)]
        public string? Usuario { get; set; }

        [StringLength(4)]
        public string? Neg { get; set; }

        // Sistema
        public int EmpresaId { get; set; }

        public bool Estado { get; set; } = true;

        public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;

        public DateTime? FechaModificacion { get; set; }
    }
}
