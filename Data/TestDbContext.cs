using GestionVentasApp.Models;
using Microsoft.EntityFrameworkCore;

namespace GestionVentasApp.Data
{
    public class TestDbContext : DbContext
    {
        public TestDbContext(DbContextOptions<TestDbContext> options) : base(options)
        {
        }

        public DbSet<Cliente> Clientes => Set<Cliente>();
        public DbSet<Asesor> Asesores => Set<Asesor>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Índice único filtrado: solo exige unicidad entre los registros
            // activos, para que un código "eliminado" (Activo=false) se pueda
            // reutilizar sin chocar con el borrado lógico.
            modelBuilder.Entity<Asesor>()
                .HasIndex(a => a.CodigoUnico)
                .IsUnique()
                .HasFilter("[Activo] = 1");

            modelBuilder.Entity<Asesor>()
                .HasOne(a => a.JefeInmediato)
                .WithMany(a => a.Subordinados)
                .HasForeignKey(a => a.JefeInmediatoId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Asesor>()
                .Property(a => a.Activo)
                .HasDefaultValue(true);

            modelBuilder.Entity<Asesor>()
                .HasQueryFilter(a => a.Activo);

            modelBuilder.Entity<Cliente>()
                .HasIndex(c => c.CodigoUnico)
                .IsUnique()
                .HasFilter("[Activo] = 1");

            modelBuilder.Entity<Cliente>()
                .HasOne(c => c.Asesor)
                .WithMany(a => a.Clientes)
                .HasForeignKey(c => c.AsesorId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Cliente>()
                .Property(c => c.Activo)
                .HasDefaultValue(true);

            modelBuilder.Entity<Cliente>()
                .HasQueryFilter(c => c.Activo);
        }
    }
}
