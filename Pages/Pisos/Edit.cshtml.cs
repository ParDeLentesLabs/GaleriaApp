using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Galeria.App.Models.DTOs;
using Galeria.App.Services.Interfaces;
using Galeria.App.Services;

namespace Galeria.App.Pages.Pisos
{
    public class EditModel : PageModel
    {
        private readonly IPisoService _pisoService;
        private readonly UserContextService _userContext;
        private readonly ILogger<EditModel> _logger;

        public EditModel(IPisoService pisoService, UserContextService userContext, ILogger<EditModel> logger)
        {
            _pisoService = pisoService;
            _userContext = userContext;
            _logger = logger;
        }

        [BindProperty]
        public UpdatePisoDto Piso { get; set; } = new UpdatePisoDto();

        [BindProperty]
        public int Id { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            try
            {
                var piso = await _pisoService.GetPisoByIdAsync(id);
                
                if (piso == null)
                {
                    TempData["Error"] = "Piso no encontrado";
                    return RedirectToPage("./Index");
                }

                Id = piso.Id;
                Piso = new UpdatePisoDto
                {
                    Nombre = piso.Nombre,
                    Numero = piso.Numero,
                    Descripcion = piso.Descripcion,
                    EsSotano = piso.EsSotano,
                    TipoSotanoId = piso.TipoSotanoId,
                    Estado = piso.Estado,
                    EmpresaId = piso.EmpresaId
                };

                return Page();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al cargar el piso {Id}", id);
                TempData["Error"] = "Error al cargar el piso";
                return RedirectToPage("./Index");
            }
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
                
                var result = await _pisoService.UpdatePisoAsync(Id, Piso);
                
                if (result == null)
                {
                    TempData["Error"] = "No se pudo actualizar el piso";
                    return Page();
                }

                TempData["Message"] = $"Piso '{Piso.Nombre}' actualizado exitosamente";
                return RedirectToPage("./Index");
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Validación fallida al actualizar el piso {Id}", Id);
                ModelState.AddModelError(string.Empty, ex.Message);
                return Page();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al actualizar el piso {Id}", Id);
                ModelState.AddModelError(string.Empty, "Error al actualizar el piso. Por favor, intente nuevamente.");
                return Page();
            }
        }
    }
}
