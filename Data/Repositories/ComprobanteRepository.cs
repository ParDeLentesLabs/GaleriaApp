using Galeria.App.Models.Domain;
using Microsoft.EntityFrameworkCore;

namespace Galeria.App.Data.Repositories
{
    public class ComprobanteRepository : IComprobanteRepository
    {
        private readonly GaleriaDbContext _context;
        private readonly ILogger<ComprobanteRepository> _logger;

        public ComprobanteRepository(GaleriaDbContext context, ILogger<ComprobanteRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IEnumerable<Comprobante>> GetAllAsync()
        {
            try
            {
                return await _context.Comprobantes
                    .Where(x => x.Estado)
                    .OrderByDescending(x => x.ComprobanteId)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all Comprobantes");
                throw;
            }
        }

        public async Task<IEnumerable<Comprobante>> GetByEmpresaAsync(int empresaId)
        {
            try
            {
                return await _context.Comprobantes
                    .Where(x => x.EmpresaId == empresaId && x.Estado)
                    .OrderByDescending(x => x.ComprobanteId)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting Comprobantes by empresa {EmpresaId}", empresaId);
                throw;
            }
        }

        public async Task<Comprobante?> GetByIdAsync(int id)
        {
            try
            {
                return await _context.Comprobantes
                    .FirstOrDefaultAsync(x => x.ComprobanteId == id && x.Estado);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting Comprobante by id {Id}", id);
                throw;
            }
        }

        public async Task<Comprobante> CreateAsync(Comprobante comprobante)
        {
            try
            {
                comprobante.FechaCreacion = DateTime.UtcNow;
                await _context.Comprobantes.AddAsync(comprobante);
                await _context.SaveChangesAsync();
                return comprobante;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating Comprobante");
                throw;
            }
        }

        public async Task<Comprobante> UpdateAsync(Comprobante comprobante)
        {
            try
            {
                comprobante.FechaModificacion = DateTime.UtcNow;
                _context.Comprobantes.Update(comprobante);
                await _context.SaveChangesAsync();
                return comprobante;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating Comprobante {Id}", comprobante.ComprobanteId);
                throw;
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            try
            {
                var comprobante = await GetByIdAsync(id);
                if (comprobante == null) return false;

                comprobante.Estado = false;
                comprobante.FechaModificacion = DateTime.UtcNow;
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting Comprobante {Id}", id);
                throw;
            }
        }
    }
}
