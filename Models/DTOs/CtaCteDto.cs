namespace Galeria.App.Models.DTOs
{
    public class CtaCteDto
    {
        public int CtaCteId { get; set; }
        public string Puesto { get; set; } = string.Empty;
        public DateTime? Fecha { get; set; }
        public string? Recibo { get; set; }
        public string? Concepto { get; set; }
        public string? CConcepto { get; set; }
        public string? Mes { get; set; }
        public int? Anno { get; set; }
        public string? Moneda { get; set; }
        public decimal? MontoD { get; set; }
        public decimal? Mora { get; set; }
        public DateTime? FechaCan { get; set; }
        public string? ReciboCan { get; set; }
        public DateTime? FechaVen { get; set; }
        public DateTime? FechaVen1 { get; set; }
        public DateTime? Hasta { get; set; }
        public string? Obs { get; set; }
        public string? Nombre { get; set; }
        public string? MarcaA { get; set; }
        public string? Marcar { get; set; }
        public DateTime? FInicio { get; set; }
        public DateTime? FFinal { get; set; }
        public string? Grupo { get; set; }
        public int? Reg { get; set; }
        public string? Piso { get; set; }
        public string? Serie { get; set; }
        public string? DNI { get; set; }
        public int EmpresaId { get; set; }
        public bool Estado { get; set; }
    }

    public class CreateCtaCteDto
    {
        public string Puesto { get; set; } = string.Empty;
        public DateTime? Fecha { get; set; }
        public string? Recibo { get; set; }
        public string? Concepto { get; set; }
        public string? CConcepto { get; set; }
        public string? Mes { get; set; }
        public int? Anno { get; set; }
        public string? Moneda { get; set; }
        public decimal? MontoD { get; set; }
        public decimal? Mora { get; set; }
        public DateTime? FechaVen { get; set; }
        public string? Obs { get; set; }
        public string? Nombre { get; set; }
        public int? Reg { get; set; }
        public int EmpresaId { get; set; }
    }

    public class UpdateCtaCteDto
    {
        public string Puesto { get; set; } = string.Empty;
        public DateTime? Fecha { get; set; }
        public string? Recibo { get; set; }
        public string? Concepto { get; set; }
        public string? CConcepto { get; set; }
        public string? Mes { get; set; }
        public int? Anno { get; set; }
        public string? Moneda { get; set; }
        public decimal? MontoD { get; set; }
        public decimal? Mora { get; set; }
        public DateTime? FechaCan { get; set; }
        public string? ReciboCan { get; set; }
        public DateTime? FechaVen { get; set; }
        public DateTime? FechaVen1 { get; set; }
        public DateTime? Hasta { get; set; }
        public string? Obs { get; set; }
        public string? Nombre { get; set; }
        public string? MarcaA { get; set; }
        public string? Marcar { get; set; }
        public DateTime? FInicio { get; set; }
        public DateTime? FFinal { get; set; }
        public string? Grupo { get; set; }
        public int? Reg { get; set; }
        public string? Piso { get; set; }
        public string? Serie { get; set; }
        public string? DNI { get; set; }
        public bool Estado { get; set; }
    }
}
