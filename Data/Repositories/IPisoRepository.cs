using Galeria.App.Models.Domain;

namespace Galeria.App.Data.Repositories
{
    public interface IPisoRepository
    {
        Task<IEnumerable<Piso>> GetAllAsync(bool includeInactive = false);
        Task<IEnumerable<Piso>> GetByEmpresaAsync(int empresaId, bool includeInactive = false);
        Task<Piso?> GetByIdAsync(int id);
        Task<Piso> CreateAsync(Piso piso);
        Task<Piso?> UpdateAsync(int id, Piso piso);
        Task<bool> DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
        Task<bool> ExistsNumeroInEmpresaAsync(int numero, int empresaId, int? excludePisoId = null);
    }
}
