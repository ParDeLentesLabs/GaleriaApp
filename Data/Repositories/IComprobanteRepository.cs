using Galeria.App.Models.Domain;

namespace Galeria.App.Data.Repositories
{
    public interface IComprobanteRepository
    {
        Task<IEnumerable<Comprobante>> GetAllAsync();
        Task<IEnumerable<Comprobante>> GetByEmpresaAsync(int empresaId);
        Task<Comprobante?> GetByIdAsync(int id);
        Task<Comprobante> CreateAsync(Comprobante comprobante);
        Task<Comprobante> UpdateAsync(Comprobante comprobante);
        Task<bool> DeleteAsync(int id);
    }
}
