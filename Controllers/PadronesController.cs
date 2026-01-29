using Microsoft.AspNetCore.Mvc;
using Galeria.App.Models.DTOs;
using Galeria.App.Services.Interfaces;

namespace Galeria.App.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PadronesController : ControllerBase
    {
        private readonly IPadronService _service;
        private readonly ILogger<PadronesController> _logger;

        public PadronesController(IPadronService service, ILogger<PadronesController> logger)
        {
            _service = service;
            _logger = logger;
        }

        // GET: api/Padrones
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PadronDto>>> GetPadrones([FromQuery] bool includeInactive = false)
        {
            try
            {
                var padrones = await _service.GetAllPadronesAsync(includeInactive);
                return Ok(padrones);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener padrones");
                return StatusCode(500, "Error al obtener los datos");
            }
        }

        // GET: api/Padrones/5
        [HttpGet("{id}")]
        public async Task<ActionResult<PadronDto>> GetPadron(int id)
        {
            try
            {
                var padron = await _service.GetPadronByIdAsync(id);
                
                if (padron == null)
                {
                    return NotFound();
                }

                return Ok(padron);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener padrón {Id}", id);
                return StatusCode(500, "Error al obtener los datos");
            }
        }

        // POST: api/Padrones
        [HttpPost]
        public async Task<ActionResult<PadronDto>> CreatePadron([FromBody] CreatePadronDto createDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var padron = await _service.CreatePadronAsync(createDto);
                return CreatedAtAction(nameof(GetPadron), new { id = padron.PadronId }, padron);
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Validación fallida al crear padrón");
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al crear padrón");
                return StatusCode(500, "Error al crear el padrón");
            }
        }

        // PUT: api/Padrones/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdatePadron(int id, [FromBody] UpdatePadronDto updateDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var padron = await _service.UpdatePadronAsync(id, updateDto);
                
                if (padron == null)
                {
                    return NotFound();
                }

                return Ok(padron);
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Validación fallida al actualizar padrón {Id}", id);
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al actualizar padrón {Id}", id);
                return StatusCode(500, "Error al actualizar el padrón");
            }
        }

        // DELETE: api/Padrones/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePadron(int id)
        {
            try
            {
                var result = await _service.DeletePadronAsync(id);
                
                if (!result)
                {
                    return NotFound();
                }

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar padrón {Id}", id);
                return StatusCode(500, "Error al eliminar el padrón");
            }
        }
    }
}
