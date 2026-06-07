using Microsoft.EntityFrameworkCore;
using ProyectoTODO.Api.Models;

namespace ProyectoTODO.Api.Data;

/// <summary>
/// Contexto de base de datos de la aplicación. Expone las tablas (DbSet)
/// y configura el mapeo de las entidades hacia SQL Server.
/// </summary>
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    /// <summary>Tabla de tareas.</summary>
    public DbSet<Tarea> Tareas => Set<Tarea>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Tarea>(entity =>
        {
            entity.HasKey(t => t.Id);

            entity.Property(t => t.Titulo)
                  .IsRequired()
                  .HasMaxLength(200);

            entity.Property(t => t.Descripcion)
                  .HasMaxLength(1000);

            entity.Property(t => t.EstaCompletada)
                  .HasDefaultValue(false);
        });
    }
}
