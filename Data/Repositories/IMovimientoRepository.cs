using Galeria.App.Models.Domain;

namespace Galeria.App.Data.Repositories
{
    public interface IMovimientoRepository
    {
        Task<IEnumerable<Movimiento>> GetAllAsync();
        Task<IEnumerable<Movimiento>> GetByEmpresaAsync(int empresaId);
        Task<IEnumerable<Movimiento>> GetByRegAsync(int reg, int empresaId);
        Task<Movimiento?> GetByIdAsync(int id);
        Task<Movimiento> CreateAsync(Movimiento movimiento);
        Task<Movimiento> UpdateAsync(Movimiento movimiento);
        Task<bool> DeleteAsync(int id);
    }
}
