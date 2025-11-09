using BackendTestDotNetAV.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace BackendTestDotNetAV.Api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<MarcaAuto> MarcasAutos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configuración de la entidad MarcaAuto
            modelBuilder.Entity<MarcaAuto>(entity =>
            {
                entity.ToTable("MarcasAutos");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Nombre)
                      .IsRequired()
                      .HasMaxLength(100);
            });

            // Datos iniciales (seed)
            modelBuilder.Entity<MarcaAuto>().HasData(
                new MarcaAuto { Id = 1, Nombre = "Toyota" },
                new MarcaAuto { Id = 2, Nombre = "Honda" },
                new MarcaAuto { Id = 3, Nombre = "Ford" }
            );
        }
    }
}
