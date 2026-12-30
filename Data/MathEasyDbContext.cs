using MathEasy_EtudeDesFonctions.Models;
using Microsoft.EntityFrameworkCore;

namespace MathEasy_EtudeDesFonctions.Data;

/// <summary>Accès à MathEasyDB, créée par Database/MathEasyDB.sql.</summary>
public class MathEasyDbContext(DbContextOptions<MathEasyDbContext> options) : DbContext(options)
{
    public DbSet<Etudiant> Etudiants => Set<Etudiant>();
    public DbSet<Chapitre> Chapitres => Set<Chapitre>();
    public DbSet<Exercice> Exercices => Set<Exercice>();
    public DbSet<Tentative> Tentatives => Set<Tentative>();
    public DbSet<Reponse> Reponses => Set<Reponse>();

    protected override void OnModelCreating(ModelBuilder modelBuilder) =>
        modelBuilder.Entity<Tentative>().Property(t => t.Score).HasPrecision(5, 2);
}
