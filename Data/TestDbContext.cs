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
            modelBuilder.Entity<Asesor>()
                .HasIndex(a => a.CodigoUnico)
                .IsUnique();

            modelBuilder.Entity<Asesor>()
                .HasOne(a => a.JefeInmediato)
                .WithMany(a => a.Subordinados)
                .HasForeignKey(a => a.JefeInmediatoId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Cliente>()
                .HasIndex(c => c.CodigoUnico)
                .IsUnique();

            modelBuilder.Entity<Cliente>()
                .HasOne(c => c.Asesor)
                .WithMany(a => a.Clientes)
                .HasForeignKey(c => c.AsesorId)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}
