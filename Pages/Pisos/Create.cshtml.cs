using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Galeria.App.Models.DTOs;
using Galeria.App.Services.Interfaces;
using Galeria.App.Services;

namespace Galeria.App.Pages.Pisos
{
    public class CreateModel : PageModel
    {
        private readonly IPisoService _pisoService;
        private readonly UserContextService _userContext;
        private readonly ILogger<CreateModel> _logger;

        public CreateModel(IPisoService pisoService, UserContextService userContext, ILogger<CreateModel> logger)
        {
            _pisoService = pisoService;
            _userContext = userContext;
            _logger = logger;
        }

        [BindProperty]
        public CreatePisoDto Piso { get; set; } = new CreatePisoDto();

        public IActionResult OnGet()
        {
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            try
            {
                // Establecer automáticamente la empresa del usuario logueado
                Piso.EmpresaId = _userContext.EmpresaId;
                
                await _pisoService.CreatePisoAsync(Piso);
                TempData["Message"] = $"Piso '{Piso.Nombre}' creado exitosamente";
                return RedirectToPage("./Index");
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Validación fallida al crear el piso");
                ModelState.AddModelError(string.Empty, ex.Message);
                return Page();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al crear el piso");
                ModelState.AddModelError(string.Empty, "Error al crear el piso. Por favor, intente nuevamente.");
                return Page();
            }
        }
    }
}
