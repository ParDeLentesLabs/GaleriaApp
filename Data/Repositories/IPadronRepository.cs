using Galeria.App.Models.Domain;

namespace Galeria.App.Data.Repositories
{
    public interface IPadronRepository
    {
        Task<IEnumerable<Padron>> GetAllAsync(bool includeInactive = false);
        Task<IEnumerable<Padron>> GetByEmpresaAsync(int empresaId, bool includeInactive = false);
        Task<Padron?> GetByIdAsync(int id);
        Task<Padron> CreateAsync(Padron padron);
        Task<Padron?> UpdateAsync(int id, Padron padron);
        Task<bool> DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
        Task<bool> ExistsPuestoInEmpresaAsync(string puesto, int empresaId, int? excludePadronId = null);
    }
}
