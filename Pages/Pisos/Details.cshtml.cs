using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Galeria.App.Models.DTOs;
using Galeria.App.Services.Interfaces;

namespace Galeria.App.Pages.Pisos
{
    public class DetailsModel : PageModel
    {
        private readonly IPisoService _pisoService;
        private readonly ILogger<DetailsModel> _logger;

        public DetailsModel(IPisoService pisoService, ILogger<DetailsModel> logger)
        {
            _pisoService = pisoService;
            _logger = logger;
        }

        public PisoDto? Piso { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            try
            {
                Piso = await _pisoService.GetPisoByIdAsync(id);
                
                if (Piso == null)
                {
                    TempData["Error"] = "Piso no encontrado";
                    return RedirectToPage("./Index");
                }

                return Page();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al cargar el piso {Id}", id);
                TempData["Error"] = "Error al cargar el piso";
                return RedirectToPage("./Index");
            }
        }
    }
}
