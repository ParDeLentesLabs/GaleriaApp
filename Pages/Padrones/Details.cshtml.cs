using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Galeria.App.Services.Interfaces;
using Galeria.App.Models.DTOs;

namespace Galeria.App.Pages.Padrones
{
    public class DetailsModel : PageModel
    {
        private readonly IPadronService _padronService;
        private readonly ILogger<DetailsModel> _logger;

        public PadronDto Padron { get; set; } = default!;

        [TempData]
        public string? ErrorMessage { get; set; }

        public DetailsModel(IPadronService padronService, ILogger<DetailsModel> logger)
        {
            _padronService = padronService;
            _logger = logger;
        }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            try
            {
                var padron = await _padronService.GetPadronByIdAsync(id);
                
                if (padron == null)
                {
                    ErrorMessage = "Padrón no encontrado";
                    return RedirectToPage("./Index");
                }

                Padron = padron;
                return Page();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al cargar detalles del padrón {Id}", id);
                ErrorMessage = "Error al cargar los detalles del padrón";
                return RedirectToPage("./Index");
            }
        }
    }
}
