using Galeria.App.Models.DTOs;

namespace Galeria.App.Services.Interfaces
{
    public interface IPadronService
    {
        Task<IEnumerable<PadronDto>> GetAllPadronesAsync(bool includeInactive = false);
        Task<IEnumerable<PadronDto>> GetPadronesByEmpresaAsync(int empresaId, bool includeInactive = false);
        Task<PadronDto?> GetPadronByIdAsync(int id);
        Task<PadronDto> CreatePadronAsync(CreatePadronDto createDto);
        Task<PadronDto?> UpdatePadronAsync(int id, UpdatePadronDto updateDto);
        Task<bool> DeletePadronAsync(int id);
    }
}
