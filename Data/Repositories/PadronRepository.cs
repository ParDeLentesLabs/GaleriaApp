using Microsoft.EntityFrameworkCore;
using Galeria.App.Models.Domain;

namespace Galeria.App.Data.Repositories
{
    public class PadronRepository : IPadronRepository
    {
        private readonly GaleriaDbContext _context;

        public PadronRepository(GaleriaDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Padron>> GetAllAsync(bool includeInactive = false)
        {
            var query = _context.Padrones
                .Include(p => p.Piso)
                .AsQueryable();
            
            if (!includeInactive)
            {
                query = query.Where(p => p.Estado);
            }

            return await query.OrderBy(p => p.Puesto).ToListAsync();
        }

        public async Task<IEnumerable<Padron>> GetByEmpresaAsync(int empresaId, bool includeInactive = false)
        {
            var query = _context.Padrones
                .Include(p => p.Piso)
                .Where(p => p.EmpresaId == empresaId);
            
            if (!includeInactive)
            {
                query = query.Where(p => p.Estado);
            }

            return await query.OrderBy(p => p.Puesto).ToListAsync();
        }

        public async Task<Padron?> GetByIdAsync(int id)
        {
            return await _context.Padrones
                .Include(p => p.Piso)
                .FirstOrDefaultAsync(p => p.PadronId == id);
        }

        public async Task<Padron> CreateAsync(Padron padron)
        {
            padron.FechaCreacion = DateTime.UtcNow;
            _context.Padrones.Add(padron);
            await _context.SaveChangesAsync();
            return padron;
        }

        public async Task<Padron?> UpdateAsync(int id, Padron padron)
        {
            var existingPadron = await _context.Padrones.FindAsync(id);
            
            if (existingPadron == null)
            {
                return null;
            }

            existingPadron.Puesto = padron.Puesto;
            existingPadron.PisoId = padron.PisoId;
            existingPadron.Nombre = padron.Nombre;
            existingPadron.DNI = padron.DNI;
            existingPadron.RUC = padron.RUC;
            existingPadron.Direccion = padron.Direccion;
            existingPadron.Telefono = padron.Telefono;
            existingPadron.Celular = padron.Celular;
            existingPadron.Email = padron.Email;
            existingPadron.Observaciones = padron.Observaciones;
            existingPadron.MontoAlquiler = padron.MontoAlquiler;
            existingPadron.Metraje = padron.Metraje;
            existingPadron.FechaInicio = padron.FechaInicio;
            existingPadron.FechaFin = padron.FechaFin;
            existingPadron.NumeroCarnet = padron.NumeroCarnet;
            existingPadron.Situacion = padron.Situacion;
            existingPadron.Estado = padron.Estado;
            existingPadron.EmpresaId = padron.EmpresaId;
            existingPadron.FechaModificacion = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return existingPadron;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var padron = await _context.Padrones.FindAsync(id);
            
            if (padron == null)
            {
                return false;
            }

            // Soft delete
            padron.Estado = false;
            padron.FechaModificacion = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Padrones.AnyAsync(p => p.PadronId == id);
        }

        public async Task<bool> ExistsPuestoInEmpresaAsync(string puesto, int empresaId, int? excludePadronId = null)
        {
            var query = _context.Padrones
                .Where(p => p.Puesto == puesto && p.EmpresaId == empresaId && p.Estado);
            
            if (excludePadronId.HasValue)
            {
                query = query.Where(p => p.PadronId != excludePadronId.Value);
            }
            
            return await query.AnyAsync();
        }
    }
}
