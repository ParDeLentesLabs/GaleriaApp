namespace Galeria.App.Models.DTOs
{
    public class MovimientoDto
    {
        public int MovimientoId { get; set; }
        public string? Documento { get; set; }
        public string? Recibo { get; set; }
        public DateTime? Fecha { get; set; }
        public string? Op { get; set; }
        public string? DNI { get; set; }
        public string? Afiliado { get; set; }
        public string? RUC { get; set; }
        public string? RL { get; set; }
        public string? Concepto { get; set; }
        public string? CCodigo { get; set; }
        public string? Codigo { get; set; }
        public string? Obs { get; set; }
        public decimal? MontoS { get; set; }
        public decimal? MontoD { get; set; }
        public decimal? Dolar { get; set; }
        public decimal? Soles { get; set; }
        public decimal? MSoles { get; set; }
        public string? Mes { get; set; }
        public int? Anno { get; set; }
        public decimal? TC { get; set; }
        public decimal? T_C { get; set; }
        public string? Moneda { get; set; }
        public DateTime? FechaMod { get; set; }
        public DateTime? FechaAnu { get; set; }
        public DateTime? FechaCon { get; set; }
        public string? HoraCon { get; set; }
        public DateTime? FechaVen1 { get; set; }
        public string? Serie { get; set; }
        public int? Reg { get; set; }
        public string? Grupo { get; set; }
        public string? Piso { get; set; }
        public DateTime? FInicio { get; set; }
        public DateTime? FFinal { get; set; }
        public string? Usuario { get; set; }
        public string? Neg { get; set; }
        public int EmpresaId { get; set; }
        public bool Estado { get; set; }
    }

    public class CreateMovimientoDto
    {
        public string? Documento { get; set; }
        public string? Recibo { get; set; }
        public DateTime? Fecha { get; set; }
        public string? Op { get; set; }
        public string? DNI { get; set; }
        public string? Afiliado { get; set; }
        public string? Concepto { get; set; }
        public decimal? MontoS { get; set; }
        public decimal? MontoD { get; set; }
        public string? Moneda { get; set; }
        public string? Mes { get; set; }
        public int? Anno { get; set; }
        public int? Reg { get; set; }
        public int EmpresaId { get; set; }
    }

    public class UpdateMovimientoDto
    {
        public string? Documento { get; set; }
        public string? Recibo { get; set; }
        public DateTime? Fecha { get; set; }
        public string? Op { get; set; }
        public string? DNI { get; set; }
        public string? Afiliado { get; set; }
        public string? RUC { get; set; }
        public string? RL { get; set; }
        public string? Concepto { get; set; }
        public string? CCodigo { get; set; }
        public string? Codigo { get; set; }
        public string? Obs { get; set; }
        public decimal? MontoS { get; set; }
        public decimal? MontoD { get; set; }
        public decimal? Dolar { get; set; }
        public decimal? Soles { get; set; }
        public decimal? MSoles { get; set; }
        public string? Mes { get; set; }
        public int? Anno { get; set; }
        public decimal? TC { get; set; }
        public decimal? T_C { get; set; }
        public string? Moneda { get; set; }
        public DateTime? FechaMod { get; set; }
        public DateTime? FechaAnu { get; set; }
        public DateTime? FechaCon { get; set; }
        public string? HoraCon { get; set; }
        public DateTime? FechaVen1 { get; set; }
        public string? Serie { get; set; }
        public int? Reg { get; set; }
        public string? Grupo { get; set; }
        public string? Piso { get; set; }
        public DateTime? FInicio { get; set; }
        public DateTime? FFinal { get; set; }
        public string? Usuario { get; set; }
        public string? Neg { get; set; }
        public bool Estado { get; set; }
    }
}
