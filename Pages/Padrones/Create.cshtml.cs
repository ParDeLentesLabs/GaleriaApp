using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Galeria.App.Services.Interfaces;
using Galeria.App.Services;
using Galeria.App.Models.DTOs;

namespace Galeria.App.Pages.Padrones
{
    public class CreateModel : PageModel
    {
        private readonly IPadronService _padronService;
        private readonly IPisoService _pisoService;
        private readonly UserContextService _userContext;
        private readonly ILogger<CreateModel> _logger;

        [BindProperty]
        public CreatePadronDto Padron { get; set; } = default!;

        public SelectList Pisos { get; set; } = default!;

        [TempData]
        public string? ErrorMessage { get; set; }

        public CreateModel(IPadronService padronService, IPisoService pisoService, UserContextService userContext, ILogger<CreateModel> logger)
        {
            _padronService = padronService;
            _pisoService = pisoService;
            _userContext = userContext;
            _logger = logger;
        }

        public async Task<IActionResult> OnGetAsync()
        {
            try
            {
                await LoadPisosAsync();
                return Page();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al cargar formulario de creación");
                ErrorMessage = "Error al cargar el formulario";
                return RedirectToPage("./Index");
            }
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                await LoadPisosAsync();
                return Page();
            }

            try
            {
                Padron.EmpresaId = _userContext.EmpresaId;
                
                _logger.LogInformation("Creando padrón para empresa {EmpresaId}", _userContext.EmpresaId);
                await _padronService.CreatePadronAsync(Padron);
                
                TempData["SuccessMessage"] = "Padrón creado correctamente";
                return RedirectToPage("./Index");
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Validación fallida al crear padrón");
                ModelState.AddModelError(string.Empty, ex.Message);
                await LoadPisosAsync();
                return Page();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al crear padrón");
                ModelState.AddModelError(string.Empty, "Error al crear el padrón");
                await LoadPisosAsync();
                return Page();
            }
        }

        private async Task LoadPisosAsync()
        {
            var pisos = await _pisoService.GetPisosByEmpresaAsync(_userContext.EmpresaId);
            Pisos = new SelectList(pisos, "Id", "Nombre");
        }
    }
}
