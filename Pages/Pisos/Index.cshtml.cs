using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Galeria.App.Models.DTOs;
using Galeria.App.Services.Interfaces;
using Galeria.App.Services;

namespace Galeria.App.Pages.Pisos
{
    public class IndexModel : PageModel
    {
        private readonly IPisoService _pisoService;
        private readonly UserContextService _userContext;
        private readonly ILogger<IndexModel> _logger;

        public IndexModel(IPisoService pisoService, UserContextService userContext, ILogger<IndexModel> logger)
        {
            _pisoService = pisoService;
            _userContext = userContext;
            _logger = logger;
        }

        public IEnumerable<PisoDto>? Pisos { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            try
            {
                // Filtrar pisos por la empresa del usuario logueado
                Pisos = await _pisoService.GetPisosByEmpresaAsync(_userContext.EmpresaId);
                return Page();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al cargar los pisos");
                TempData["Error"] = "Error al cargar los pisos. Por favor, intente nuevamente.";
                Pisos = new List<PisoDto>();
                return Page();
            }
        }

        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            try
            {
                var result = await _pisoService.DeletePisoAsync(id);
                
                if (result)
                {
                    TempData["Message"] = "Piso eliminado exitosamente";
                }
                else
                {
                    TempData["Error"] = "No se pudo eliminar el piso";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar el piso {Id}", id);
                TempData["Error"] = "Error al eliminar el piso. Por favor, intente nuevamente.";
            }

            return RedirectToPage();
        }
    }
}
