using Galeria.App.Models.DTOs;

namespace Galeria.App.Services.Interfaces
{
    public interface IPisoService
    {
        Task<IEnumerable<PisoDto>> GetAllPisosAsync(bool includeInactive = false);
        Task<IEnumerable<PisoDto>> GetPisosByEmpresaAsync(int empresaId, bool includeInactive = false);
        Task<PisoDto?> GetPisoByIdAsync(int id);
        Task<PisoDto> CreatePisoAsync(CreatePisoDto createDto);
        Task<PisoDto?> UpdatePisoAsync(int id, UpdatePisoDto updateDto);
        Task<bool> DeletePisoAsync(int id);
    }
}
