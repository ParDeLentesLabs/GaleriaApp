using AutoMapper;
using Galeria.App.Data.Repositories;
using Galeria.App.Models.Domain;
using Galeria.App.Models.DTOs;
using Galeria.App.Services.Interfaces;

namespace Galeria.App.Services
{
    public class PisoService : IPisoService
    {
        private readonly IPisoRepository _repository;
        private readonly IMapper _mapper;
        private readonly ILogger<PisoService> _logger;

        public PisoService(IPisoRepository repository, IMapper mapper, ILogger<PisoService> logger)
        {
            _repository = repository;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<IEnumerable<PisoDto>> GetAllPisosAsync(bool includeInactive = false)
        {
            _logger.LogInformation("Obteniendo todos los pisos (incluir inactivos: {IncludeInactive})", includeInactive);
            var pisos = await _repository.GetAllAsync(includeInactive);
            return _mapper.Map<IEnumerable<PisoDto>>(pisos);
        }

        public async Task<IEnumerable<PisoDto>> GetPisosByEmpresaAsync(int empresaId, bool includeInactive = false)
        {
            _logger.LogInformation("Obteniendo pisos de empresa {EmpresaId} (incluir inactivos: {IncludeInactive})", empresaId, includeInactive);
            var pisos = await _repository.GetByEmpresaAsync(empresaId, includeInactive);
            return _mapper.Map<IEnumerable<PisoDto>>(pisos);
        }

        public async Task<PisoDto?> GetPisoByIdAsync(int id)
        {
            _logger.LogInformation("Obteniendo piso con ID: {Id}", id);
            var piso = await _repository.GetByIdAsync(id);
            
            if (piso == null)
            {
                _logger.LogWarning("Piso con ID {Id} no encontrado", id);
                return null;
            }

            return _mapper.Map<PisoDto>(piso);
        }

        public async Task<PisoDto> CreatePisoAsync(CreatePisoDto createDto)
        {
            _logger.LogInformation("Creando nuevo piso: {Nombre}", createDto.Nombre);
            
            // Validar que no exista otro piso con el mismo número en la empresa
            var exists = await _repository.ExistsNumeroInEmpresaAsync(createDto.Numero, createDto.EmpresaId);
            if (exists)
            {
                _logger.LogWarning("Ya existe un piso con número {Numero} en la empresa {EmpresaId}", createDto.Numero, createDto.EmpresaId);
                throw new InvalidOperationException($"Ya existe un piso con el número {createDto.Numero} en este edificio");
            }
            
            var piso = _mapper.Map<Piso>(createDto);
            var createdPiso = await _repository.CreateAsync(piso);
            
            _logger.LogInformation("Piso creado exitosamente con ID: {Id}", createdPiso.Id);
            return _mapper.Map<PisoDto>(createdPiso);
        }

        public async Task<PisoDto?> UpdatePisoAsync(int id, UpdatePisoDto updateDto)
        {
            _logger.LogInformation("Actualizando piso con ID: {Id}", id);
            
            // Validar que no exista otro piso con el mismo número en la empresa (excluyendo el actual)
            var exists = await _repository.ExistsNumeroInEmpresaAsync(updateDto.Numero, updateDto.EmpresaId, id);
            if (exists)
            {
                _logger.LogWarning("Ya existe otro piso con número {Numero} en la empresa {EmpresaId}", updateDto.Numero, updateDto.EmpresaId);
                throw new InvalidOperationException($"Ya existe otro piso con el número {updateDto.Numero} en este edificio");
            }
            
            var piso = _mapper.Map<Piso>(updateDto);
            var updatedPiso = await _repository.UpdateAsync(id, piso);
            
            if (updatedPiso == null)
            {
                _logger.LogWarning("Piso con ID {Id} no encontrado para actualizar", id);
                return null;
            }

            _logger.LogInformation("Piso con ID {Id} actualizado exitosamente", id);
            return _mapper.Map<PisoDto>(updatedPiso);
        }

        public async Task<bool> DeletePisoAsync(int id)
        {
            _logger.LogInformation("Eliminando (soft delete) piso con ID: {Id}", id);
            
            var result = await _repository.DeleteAsync(id);
            
            if (!result)
            {
                _logger.LogWarning("Piso con ID {Id} no encontrado para eliminar", id);
            }
            else
            {
                _logger.LogInformation("Piso con ID {Id} eliminado exitosamente", id);
            }

            return result;
        }
    }
}
