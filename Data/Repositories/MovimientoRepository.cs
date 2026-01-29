using Galeria.App.Models.Domain;
using Microsoft.EntityFrameworkCore;

namespace Galeria.App.Data.Repositories
{
    public class MovimientoRepository : IMovimientoRepository
    {
        private readonly GaleriaDbContext _context;
        private readonly ILogger<MovimientoRepository> _logger;

        public MovimientoRepository(GaleriaDbContext context, ILogger<MovimientoRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IEnumerable<Movimiento>> GetAllAsync()
        {
            try
            {
                return await _context.Movimientos
                    .Where(x => x.Estado)
                    .OrderByDescending(x => x.Fecha)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all Movimientos");
                throw;
            }
        }

        public async Task<IEnumerable<Movimiento>> GetByEmpresaAsync(int empresaId)
        {
            try
            {
                return await _context.Movimientos
                    .Where(x => x.EmpresaId == empresaId && x.Estado)
                    .OrderByDescending(x => x.Fecha)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting Movimientos by empresa {EmpresaId}", empresaId);
                throw;
            }
        }

        public async Task<IEnumerable<Movimiento>> GetByRegAsync(int reg, int empresaId)
        {
            try
            {
                return await _context.Movimientos
                    .Where(x => x.Reg == reg && x.EmpresaId == empresaId && x.Estado)
                    .OrderByDescending(x => x.Fecha)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting Movimientos by reg {Reg}", reg);
                throw;
            }
        }

        public async Task<Movimiento?> GetByIdAsync(int id)
        {
            try
            {
                return await _context.Movimientos
                    .FirstOrDefaultAsync(x => x.MovimientoId == id && x.Estado);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting Movimiento by id {Id}", id);
                throw;
            }
        }

        public async Task<Movimiento> CreateAsync(Movimiento movimiento)
        {
            try
            {
                movimiento.FechaCreacion = DateTime.UtcNow;
                await _context.Movimientos.AddAsync(movimiento);
                await _context.SaveChangesAsync();
                return movimiento;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating Movimiento");
                throw;
            }
        }

        public async Task<Movimiento> UpdateAsync(Movimiento movimiento)
        {
            try
            {
                movimiento.FechaModificacion = DateTime.UtcNow;
                _context.Movimientos.Update(movimiento);
                await _context.SaveChangesAsync();
                return movimiento;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating Movimiento {Id}", movimiento.MovimientoId);
                throw;
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            try
            {
                var movimiento = await GetByIdAsync(id);
                if (movimiento == null) return false;

                movimiento.Estado = false;
                movimiento.FechaModificacion = DateTime.UtcNow;
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting Movimiento {Id}", id);
                throw;
            }
        }
    }
}
