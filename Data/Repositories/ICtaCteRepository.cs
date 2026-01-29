using Galeria.App.Models.Domain;

namespace Galeria.App.Data.Repositories
{
    public interface ICtaCteRepository
    {
        Task<IEnumerable<CtaCte>> GetAllAsync();
        Task<IEnumerable<CtaCte>> GetByEmpresaAsync(int empresaId);
        Task<IEnumerable<CtaCte>> GetByRegAsync(int reg, int empresaId);
        Task<CtaCte?> GetByIdAsync(int id);
        Task<CtaCte> CreateAsync(CtaCte ctaCte);
        Task<CtaCte> UpdateAsync(CtaCte ctaCte);
        Task<bool> DeleteAsync(int id);
    }
}
