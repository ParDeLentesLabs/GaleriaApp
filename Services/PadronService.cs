using AutoMapper;
using Galeria.App.Data.Repositories;
using Galeria.App.Models.Domain;
using Galeria.App.Models.DTOs;
using Galeria.App.Services.Interfaces;

namespace Galeria.App.Services
{
    public class PadronService : IPadronService
    {
        private readonly IPadronRepository _repository;
        private readonly IMapper _mapper;
        private readonly ILogger<PadronService> _logger;

        public PadronService(IPadronRepository repository, IMapper mapper, ILogger<PadronService> logger)
        {
            _repository = repository;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<IEnumerable<PadronDto>> GetAllPadronesAsync(bool includeInactive = false)
        {
            _logger.LogInformation("Obteniendo todos los padrones (incluir inactivos: {IncludeInactive})", includeInactive);
            var padrones = await _repository.GetAllAsync(includeInactive);
            var padronesDtos = _mapper.Map<IEnumerable<PadronDto>>(padrones);
            
            // Mapear el nombre del piso
            foreach (var dto in padronesDtos)
            {
                var padron = padrones.FirstOrDefault(p => p.PadronId == dto.PadronId);
                if (padron?.Piso != null)
                {
                    dto.PisoNombre = padron.Piso.Nombre;
                }
            }
            
            return padronesDtos;
        }

        public async Task<IEnumerable<PadronDto>> GetPadronesByEmpresaAsync(int empresaId, bool includeInactive = false)
        {
            _logger.LogInformation("Obteniendo padrones de empresa {EmpresaId} (incluir inactivos: {IncludeInactive})", empresaId, includeInactive);
            var padrones = await _repository.GetByEmpresaAsync(empresaId, includeInactive);
            var padronesDtos = _mapper.Map<IEnumerable<PadronDto>>(padrones);
            
            // Mapear el nombre del piso
            foreach (var dto in padronesDtos)
            {
                var padron = padrones.FirstOrDefault(p => p.PadronId == dto.PadronId);
                if (padron?.Piso != null)
                {
                    dto.PisoNombre = padron.Piso.Nombre;
                }
            }
            
            return padronesDtos;
        }

        public async Task<PadronDto?> GetPadronByIdAsync(int id)
        {
            _logger.LogInformation("Obteniendo padrón con ID: {Id}", id);
            var padron = await _repository.GetByIdAsync(id);
            
            if (padron == null)
            {
                _logger.LogWarning("Padrón con ID {Id} no encontrado", id);
                return null;
            }

            var dto = _mapper.Map<PadronDto>(padron);
            if (padron.Piso != null)
            {
                dto.PisoNombre = padron.Piso.Nombre;
            }
            
            return dto;
        }

        public async Task<PadronDto> CreatePadronAsync(CreatePadronDto createDto)
        {
            _logger.LogInformation("Creando nuevo padrón: {Puesto} - {Nombre}", createDto.Puesto, createDto.Nombre);
            
            // Validar que no exista otro padrón con el mismo puesto en la empresa
            var exists = await _repository.ExistsPuestoInEmpresaAsync(createDto.Puesto, createDto.EmpresaId);
            if (exists)
            {
                _logger.LogWarning("Ya existe un padrón con puesto {Puesto} en la empresa {EmpresaId}", createDto.Puesto, createDto.EmpresaId);
                throw new InvalidOperationException($"Ya existe un puesto {createDto.Puesto} en este edificio");
            }
            
            var padron = _mapper.Map<Padron>(createDto);
            var createdPadron = await _repository.CreateAsync(padron);
            
            _logger.LogInformation("Padrón creado exitosamente con ID: {Id}", createdPadron.PadronId);
            return _mapper.Map<PadronDto>(createdPadron);
        }

        public async Task<PadronDto?> UpdatePadronAsync(int id, UpdatePadronDto updateDto)
        {
            _logger.LogInformation("Actualizando padrón con ID: {Id}", id);
            
            // Validar que no exista otro padrón con el mismo puesto en la empresa (excluyendo el actual)
            var exists = await _repository.ExistsPuestoInEmpresaAsync(updateDto.Puesto, updateDto.EmpresaId, id);
            if (exists)
            {
                _logger.LogWarning("Ya existe otro padrón con puesto {Puesto} en la empresa {EmpresaId}", updateDto.Puesto, updateDto.EmpresaId);
                throw new InvalidOperationException($"Ya existe otro puesto {updateDto.Puesto} en este edificio");
            }
            
            var padron = _mapper.Map<Padron>(updateDto);
            var updatedPadron = await _repository.UpdateAsync(id, padron);
            
            if (updatedPadron == null)
            {
                _logger.LogWarning("Padrón con ID {Id} no encontrado para actualizar", id);
                return null;
            }

            _logger.LogInformation("Padrón con ID {Id} actualizado exitosamente", id);
            return _mapper.Map<PadronDto>(updatedPadron);
        }

        public async Task<bool> DeletePadronAsync(int id)
        {
            _logger.LogInformation("Eliminando (soft delete) padrón con ID: {Id}", id);
            
            var result = await _repository.DeleteAsync(id);
            
            if (!result)
            {
                _logger.LogWarning("Padrón con ID {Id} no encontrado para eliminar", id);
            }
            else
            {
                _logger.LogInformation("Padrón con ID {Id} eliminado exitosamente", id);
            }

            return result;
        }
    }
}
