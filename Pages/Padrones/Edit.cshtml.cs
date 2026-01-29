using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Galeria.App.Services.Interfaces;
using Galeria.App.Services;
using Galeria.App.Models.DTOs;

namespace Galeria.App.Pages.Padrones
{
    public class EditModel : PageModel
    {
        private readonly IPadronService _padronService;
        private readonly IPisoService _pisoService;
        private readonly UserContextService _userContext;
        private readonly ILogger<EditModel> _logger;

        [BindProperty]
        public UpdatePadronDto Padron { get; set; } = default!;

        public SelectList Pisos { get; set; } = default!;

        public int PadronId { get; set; }

        [TempData]
        public string? ErrorMessage { get; set; }

        public EditModel(IPadronService padronService, IPisoService pisoService, UserContextService userContext, ILogger<EditModel> logger)
        {
            _padronService = padronService;
            _pisoService = pisoService;
            _userContext = userContext;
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

                PadronId = id;
                Padron = new UpdatePadronDto
                {
                    Puesto = padron.Puesto,
                    PisoId = padron.PisoId,
                    Nombre = padron.Nombre,
                    DNI = padron.DNI,
                    RUC = padron.RUC,
                    Direccion = padron.Direccion,
                    Telefono = padron.Telefono,
                    Celular = padron.Celular,
                    Email = padron.Email,
                    Observaciones = padron.Observaciones,
                    MontoAlquiler = padron.MontoAlquiler,
                    Metraje = padron.Metraje,
                    FechaInicio = padron.FechaInicio,
                    FechaFin = padron.FechaFin,
                    NumeroCarnet = padron.NumeroCarnet,
                    Situacion = padron.Situacion,
                    Estado = padron.Estado,
                    EmpresaId = padron.EmpresaId
                };

                await LoadPisosAsync();
                return Page();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al cargar padrón para editar");
                ErrorMessage = "Error al cargar el padrón";
                return RedirectToPage("./Index");
            }
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            PadronId = id;

            if (!ModelState.IsValid)
            {
                await LoadPisosAsync();
                return Page();
            }

            try
            {
                Padron.EmpresaId = _userContext.EmpresaId;
                
                _logger.LogInformation("Actualizando padrón {Id}", id);
                var updated = await _padronService.UpdatePadronAsync(id, Padron);
                
                if (updated == null)
                {
                    ErrorMessage = "Padrón no encontrado";
                    return RedirectToPage("./Index");
                }

                TempData["SuccessMessage"] = "Padrón actualizado correctamente";
                return RedirectToPage("./Index");
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Validación fallida al actualizar padrón");
                ModelState.AddModelError(string.Empty, ex.Message);
                await LoadPisosAsync();
                return Page();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al actualizar padrón");
                ModelState.AddModelError(string.Empty, "Error al actualizar el padrón");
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
