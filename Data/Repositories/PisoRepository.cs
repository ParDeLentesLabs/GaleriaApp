using Microsoft.EntityFrameworkCore;
using Galeria.App.Models.Domain;

namespace Galeria.App.Data.Repositories
{
    public class PisoRepository : IPisoRepository
    {
        private readonly GaleriaDbContext _context;

        public PisoRepository(GaleriaDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Piso>> GetAllAsync(bool includeInactive = false)
        {
            var query = _context.Pisos.AsQueryable();
            
            if (!includeInactive)
            {
                query = query.Where(p => p.Estado);
            }

            return await query.OrderBy(p => p.Numero).ToListAsync();
        }

        public async Task<IEnumerable<Piso>> GetByEmpresaAsync(int empresaId, bool includeInactive = false)
        {
            var query = _context.Pisos
                .Where(p => p.EmpresaId == empresaId);
            
            if (!includeInactive)
            {
                query = query.Where(p => p.Estado);
            }

            return await query.OrderBy(p => p.Numero).ToListAsync();
        }

        public async Task<Piso?> GetByIdAsync(int id)
        {
            return await _context.Pisos.FindAsync(id);
        }

        public async Task<Piso> CreateAsync(Piso piso)
        {
            piso.FechaCreacion = DateTime.UtcNow;
            _context.Pisos.Add(piso);
            await _context.SaveChangesAsync();
            return piso;
        }

        public async Task<Piso?> UpdateAsync(int id, Piso piso)
        {
            var existingPiso = await _context.Pisos.FindAsync(id);
            
            if (existingPiso == null)
            {
                return null;
            }

            existingPiso.Nombre = piso.Nombre;
            existingPiso.Numero = piso.Numero;
            existingPiso.Descripcion = piso.Descripcion;
            existingPiso.EsSotano = piso.EsSotano;
            existingPiso.TipoSotanoId = piso.TipoSotanoId;
            existingPiso.Estado = piso.Estado;
            existingPiso.EmpresaId = piso.EmpresaId;
            existingPiso.FechaModificacion = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return existingPiso;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var piso = await _context.Pisos.FindAsync(id);
            
            if (piso == null)
            {
                return false;
            }

            // Soft delete
            piso.Estado = false;
            piso.FechaModificacion = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Pisos.AnyAsync(p => p.Id == id);
        }

        public async Task<bool> ExistsNumeroInEmpresaAsync(int numero, int empresaId, int? excludePisoId = null)
        {
            var query = _context.Pisos
                .Where(p => p.Numero == numero && p.EmpresaId == empresaId && p.Estado);
            
            if (excludePisoId.HasValue)
            {
                query = query.Where(p => p.Id != excludePisoId.Value);
            }
            
            return await query.AnyAsync();
        }
    }
}
