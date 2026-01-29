using Microsoft.AspNetCore.Mvc;
using Galeria.App.Models.DTOs;
using Galeria.App.Services.Interfaces;

namespace Galeria.App.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PisosController : ControllerBase
    {
        private readonly IPisoService _pisoService;
        private readonly ILogger<PisosController> _logger;

        public PisosController(IPisoService pisoService, ILogger<PisosController> logger)
        {
            _pisoService = pisoService;
            _logger = logger;
        }

        /// <summary>
        /// Obtiene todos los pisos activos
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PisoDto>>> GetAll([FromQuery] bool includeInactive = false)
        {
            try
            {
                var pisos = await _pisoService.GetAllPisosAsync(includeInactive);
                return Ok(pisos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener los pisos");
                return StatusCode(500, "Error interno del servidor");
            }
        }

        /// <summary>
        /// Obtiene un piso por ID
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<PisoDto>> GetById(int id)
        {
            try
            {
                var piso = await _pisoService.GetPisoByIdAsync(id);
                
                if (piso == null)
                {
                    return NotFound($"Piso con ID {id} no encontrado");
                }

                return Ok(piso);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener el piso con ID {Id}", id);
                return StatusCode(500, "Error interno del servidor");
            }
        }

        /// <summary>
        /// Crea un nuevo piso
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<PisoDto>> Create([FromBody] CreatePisoDto createDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var piso = await _pisoService.CreatePisoAsync(createDto);
                return CreatedAtAction(nameof(GetById), new { id = piso.Id }, piso);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al crear el piso");
                return StatusCode(500, "Error interno del servidor");
            }
        }

        /// <summary>
        /// Actualiza un piso existente
        /// </summary>
        [HttpPut("{id}")]
        public async Task<ActionResult<PisoDto>> Update(int id, [FromBody] UpdatePisoDto updateDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var piso = await _pisoService.UpdatePisoAsync(id, updateDto);
                
                if (piso == null)
                {
                    return NotFound($"Piso con ID {id} no encontrado");
                }

                return Ok(piso);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al actualizar el piso con ID {Id}", id);
                return StatusCode(500, "Error interno del servidor");
            }
        }

        /// <summary>
        /// Elimina (desactiva) un piso
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            try
            {
                var result = await _pisoService.DeletePisoAsync(id);
                
                if (!result)
                {
                    return NotFound($"Piso con ID {id} no encontrado");
                }

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar el piso con ID {Id}", id);
                return StatusCode(500, "Error interno del servidor");
            }
        }
    }
}
