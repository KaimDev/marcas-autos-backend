using backend_dotnet.Entities;
using Microsoft.EntityFrameworkCore;

namespace backend_dotnet.Data;

/// <summary>
/// DbContext de la aplicación. Configura la conexión a PostgreSQL y el modelo.
/// </summary>
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<MarcaAuto> MarcasAutos => Set<MarcaAuto>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configuración explícita de la entidad
        modelBuilder.Entity<MarcaAuto>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Nombre).IsRequired().HasMaxLength(100);
        });

        // Seed data: al menos tres marcas de autos
        modelBuilder.Entity<MarcaAuto>().HasData(
            new MarcaAuto { Id = 1, Nombre = "Toyota" },
            new MarcaAuto { Id = 2, Nombre = "Ford" },
            new MarcaAuto { Id = 3, Nombre = "Volkswagen" }
        );
    }
}