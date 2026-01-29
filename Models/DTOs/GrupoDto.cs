namespace Galeria.App.Models.DTOs
{
    public class GrupoDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public DateTime FechaCreacion { get; set; }
        public DateTime? FechaModificacion { get; set; }
        public bool Activo { get; set; }
    }

    public class CreateGrupoDto
    {
        public string Nombre { get; set; } = string.Empty;
    }

    public class UpdateGrupoDto
    {
        public string Nombre { get; set; } = string.Empty;
        public bool Activo { get; set; }
    }
}
