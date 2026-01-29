namespace Galeria.App.Models.DTOs
{
    public class ComprobanteDto
    {
        public int ComprobanteId { get; set; }
        public string? Documento { get; set; }
        public int? Numero { get; set; }
        public int EmpresaId { get; set; }
        public bool Estado { get; set; }
    }

    public class CreateComprobanteDto
    {
        public string? Documento { get; set; }
        public int? Numero { get; set; }
        public int EmpresaId { get; set; }
    }

    public class UpdateComprobanteDto
    {
        public string? Documento { get; set; }
        public int? Numero { get; set; }
        public bool Estado { get; set; }
    }
}
