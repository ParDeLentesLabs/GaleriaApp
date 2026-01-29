using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc;
using Galeria.App.Services.Interfaces;
using Galeria.App.Services;
using Galeria.App.Models.DTOs;

namespace Galeria.App.Pages.Padrones
{
    public class IndexModel : PageModel
    {
        private readonly IPadronReporteService _reporteService;
        private readonly UserContextService _userContext;
        private readonly ILogger<IndexModel> _logger;

        public List<PadronReporteDto> Reporte { get; set; } = new List<PadronReporteDto>();
        public PadronReporteTotalesDto Totales { get; set; } = new PadronReporteTotalesDto();

        [BindProperty(SupportsGet = true)]
        public bool MostrarAntiguos { get; set; }

        [BindProperty(SupportsGet = true)]
        public bool OcultarCancelados { get; set; }

        [BindProperty(SupportsGet = true)]
        public bool VerTodos { get; set; }

        [TempData]
        public string? SuccessMessage { get; set; }

        [TempData]
        public string? ErrorMessage { get; set; }

        public IndexModel(
            IPadronReporteService reporteService, 
            UserContextService userContext, 
            ILogger<IndexModel> logger)
        {
            _reporteService = reporteService;
            _userContext = userContext;
            _logger = logger;
        }

        public async Task OnGetAsync()
        {
            try
            {
                _logger.LogInformation("Cargando reporte de padrones para empresa {EmpresaId}", _userContext.EmpresaId);
                Reporte = await _reporteService.GetReporteAsync(_userContext.EmpresaId, MostrarAntiguos, OcultarCancelados, VerTodos);
                Totales = await _reporteService.GetTotalesAsync(Reporte);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al cargar el reporte de padrones");
                ErrorMessage = "Error al cargar el reporte de padrones";
                Reporte = new List<PadronReporteDto>();
            }
        }
    }
}
