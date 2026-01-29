using Galeria.App.Models.Domain;
using Microsoft.EntityFrameworkCore;

namespace Galeria.App.Data.Repositories
{
    public class CtaCteRepository : ICtaCteRepository
    {
        private readonly GaleriaDbContext _context;
        private readonly ILogger<CtaCteRepository> _logger;

        public CtaCteRepository(GaleriaDbContext context, ILogger<CtaCteRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IEnumerable<CtaCte>> GetAllAsync()
        {
            try
            {
                return await _context.CtaCtes
                    .Where(x => x.Estado)
                    .OrderByDescending(x => x.Fecha)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all CtaCtes");
                throw;
            }
        }

        public async Task<IEnumerable<CtaCte>> GetByEmpresaAsync(int empresaId)
        {
            try
            {
                return await _context.CtaCtes
                    .Where(x => x.EmpresaId == empresaId && x.Estado)
                    .OrderByDescending(x => x.Fecha)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting CtaCtes by empresa {EmpresaId}", empresaId);
                throw;
            }
        }

        public async Task<IEnumerable<CtaCte>> GetByRegAsync(int reg, int empresaId)
        {
            try
            {
                return await _context.CtaCtes
                    .Where(x => x.Reg == reg && x.EmpresaId == empresaId && x.Estado)
                    .OrderByDescending(x => x.Fecha)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting CtaCtes by reg {Reg}", reg);
                throw;
            }
        }

        public async Task<CtaCte?> GetByIdAsync(int id)
        {
            try
            {
                return await _context.CtaCtes
                    .FirstOrDefaultAsync(x => x.CtaCteId == id && x.Estado);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting CtaCte by id {Id}", id);
                throw;
            }
        }

        public async Task<CtaCte> CreateAsync(CtaCte ctaCte)
        {
            try
            {
                ctaCte.FechaCreacion = DateTime.UtcNow;
                await _context.CtaCtes.AddAsync(ctaCte);
                await _context.SaveChangesAsync();
                return ctaCte;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating CtaCte");
                throw;
            }
        }

        public async Task<CtaCte> UpdateAsync(CtaCte ctaCte)
        {
            try
            {
                ctaCte.FechaModificacion = DateTime.UtcNow;
                _context.CtaCtes.Update(ctaCte);
                await _context.SaveChangesAsync();
                return ctaCte;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating CtaCte {Id}", ctaCte.CtaCteId);
                throw;
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            try
            {
                var ctaCte = await GetByIdAsync(id);
                if (ctaCte == null) return false;

                ctaCte.Estado = false;
                ctaCte.FechaModificacion = DateTime.UtcNow;
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting CtaCte {Id}", id);
                throw;
            }
        }
    }
}
