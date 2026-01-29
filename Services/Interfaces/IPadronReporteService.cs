using Galeria.App.Models.DTOs;

namespace Galeria.App.Services.Interfaces
{
    public interface IPadronReporteService
    {
        Task<List<PadronReporteDto>> GetReporteAsync(int empresaId, bool mostrarAntiguos = false, bool ocultarCancelados = false, bool verTodos = false);
        Task<PadronReporteTotalesDto> GetTotalesAsync(List<PadronReporteDto> reporte);
    }
}
