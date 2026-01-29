using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Galeria.App.Models.Domain
{
    [Table("Piso")]
    public class Piso
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("PisoId")]
        public int Id { get; set; }

        [Required]
        [Column("Nombre")]
        [StringLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [Column("Numero")]
        public int Numero { get; set; }

        [Column("Descripcion")]
        [StringLength(500)]
        public string? Descripcion { get; set; }

        [Column("EsSotano")]
        public bool EsSotano { get; set; } = false;

        [Column("TipoSotanoId")]
        public int? TipoSotanoId { get; set; }

        [Column("Estado")]
        public bool Estado { get; set; } = true;

        [Column("EmpresaId")]
        public int EmpresaId { get; set; }

        [Column("FechaCreacion")]
        public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;

        [Column("FechaModificacion")]
        public DateTime? FechaModificacion { get; set; }
    }
}
