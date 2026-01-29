using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Galeria.App.Models.Domain
{
    [Table("CtaCte")]
    public class CtaCte
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int CtaCteId { get; set; }

        // Campos principales
        [Required]
        [StringLength(20)]
        public string Puesto { get; set; } = string.Empty;

        public DateTime? Fecha { get; set; }

        [StringLength(10)]
        public string? Recibo { get; set; }

        [StringLength(50)]
        public string? Concepto { get; set; }

        [StringLength(15)]
        public string? CConcepto { get; set; }

        // Periodo
        [StringLength(2)]
        public string? Mes { get; set; }

        public int? Anno { get; set; }

        // Montos
        [StringLength(10)]
        public string? Moneda { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal? MontoD { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal? Mora { get; set; }

        // Fechas de pago
        public DateTime? FechaCan { get; set; }

        [StringLength(10)]
        public string? ReciboCan { get; set; }

        public DateTime? FechaVen { get; set; }

        public DateTime? FechaVen1 { get; set; }

        public DateTime? Hasta { get; set; }

        // Información adicional
        [StringLength(60)]
        public string? Obs { get; set; }

        [StringLength(40)]
        public string? Nombre { get; set; }

        [StringLength(1)]
        public string? MarcaA { get; set; }

        [StringLength(2)]
        public string? Marcar { get; set; }

        // Datos relacionados
        public DateTime? FInicio { get; set; }

        public DateTime? FFinal { get; set; }

        [StringLength(20)]
        public string? Grupo { get; set; }

        public int? Reg { get; set; }

        [StringLength(20)]
        public string? Piso { get; set; }

        [StringLength(20)]
        public string? Serie { get; set; }

        [StringLength(10)]
        public string? DNI { get; set; }

        // Sistema
        public int EmpresaId { get; set; }

        public bool Estado { get; set; } = true;

        public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;

        public DateTime? FechaModificacion { get; set; }
    }
}
