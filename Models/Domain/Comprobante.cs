using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Galeria.App.Models.Domain
{
    [Table("Comprobante")]
    public class Comprobante
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ComprobanteId { get; set; }

        // Campos del DBF
        [StringLength(30)]
        public string? Documento { get; set; }

        public int? Numero { get; set; }

        // Sistema
        public int EmpresaId { get; set; }

        public bool Estado { get; set; } = true;

        public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;

        public DateTime? FechaModificacion { get; set; }
    }
}
