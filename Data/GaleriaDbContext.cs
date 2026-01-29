using Microsoft.EntityFrameworkCore;
using Galeria.App.Models.Domain;

namespace Galeria.App.Data
{
    public class GaleriaDbContext : DbContext
    {
        public GaleriaDbContext(DbContextOptions<GaleriaDbContext> options) : base(options)
        {
        }

        public DbSet<Piso> Pisos { get; set; }
        public DbSet<Grupo> Grupos { get; set; }
        public DbSet<Padron> Padrones { get; set; }
        public DbSet<CtaCte> CtaCtes { get; set; }
        public DbSet<Movimiento> Movimientos { get; set; }
        public DbSet<Comprobante> Comprobantes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // No seed data - la tabla ya existe en el VPS con datos
            modelBuilder.Entity<Piso>(entity =>
            {
                entity.HasIndex(e => e.Nombre);
                entity.HasIndex(e => e.Estado);
                entity.HasIndex(e => e.Numero);
            });

            modelBuilder.Entity<Grupo>(entity =>
            {
                entity.HasIndex(e => e.Nombre).IsUnique();
            });

            modelBuilder.Entity<Padron>(entity =>
            {
                entity.HasIndex(e => e.Puesto);
                entity.HasIndex(e => e.Estado);
                entity.HasIndex(e => new { e.EmpresaId, e.Puesto });
                
                entity.HasOne(e => e.Piso)
                      .WithMany()
                      .HasForeignKey(e => e.PisoId)
                      .OnDelete(DeleteBehavior.SetNull);
            });

            modelBuilder.Entity<CtaCte>(entity =>
            {
                entity.HasIndex(e => e.Puesto);
                entity.HasIndex(e => e.Fecha);
                entity.HasIndex(e => e.Recibo);
                entity.HasIndex(e => e.EmpresaId);
                entity.HasIndex(e => e.Reg);
            });

            modelBuilder.Entity<Movimiento>(entity =>
            {
                entity.HasIndex(e => e.Documento);
                entity.HasIndex(e => e.Fecha);
                entity.HasIndex(e => e.Op);
                entity.HasIndex(e => e.EmpresaId);
                entity.HasIndex(e => e.Reg);
                entity.HasIndex(e => e.Recibo);
            });

            modelBuilder.Entity<Comprobante>(entity =>
            {
                entity.HasIndex(e => e.Documento);
                entity.HasIndex(e => e.Numero);
                entity.HasIndex(e => e.EmpresaId);
            });
        }
    }
}
