using Microsoft.EntityFrameworkCore;
using MiApi.Models;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {}

    public DbSet<Tarea> Tareas => Set<Tarea>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Tarea>().HasData(
            new Tarea { Id = 1, Titulo = "Estudiar API", Completada = false },
            new Tarea { Id = 2, Titulo = "Hacer proyecto", Completada = false },
            new Tarea { Id = 3, Titulo = "Dormir", Completada = true }
        );
    }
}