using Microsoft.EntityFrameworkCore;
using SII.Tutorias.Web.Models.Entities;

namespace SII.Tutorias.Web.Models;

public class TutoriasDbContext : DbContext
{
    public TutoriasDbContext(DbContextOptions<TutoriasDbContext> options) : base(options) { }

    public DbSet<Docente> Docentes => Set<Docente>();
    public DbSet<Estudiante> Estudiantes => Set<Estudiante>();
    public DbSet<AsignacionTutoria> AsignacionesTutoria => Set<AsignacionTutoria>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<AsignacionTutoria>()
            .Property(a => a.Estatus)
            .HasConversion<string>();

        modelBuilder.Entity<AsignacionTutoria>()
            .HasIndex(a => new { a.EstudianteId, a.Estatus });

        modelBuilder.Entity<Estudiante>()
            .HasIndex(e => new { e.CarreraClave, e.Semestre, e.Grupo });

        modelBuilder.Entity<Estudiante>()
            .Property(e => e.Genero)
            .HasConversion<string>()
            .HasMaxLength(15);
    }
}