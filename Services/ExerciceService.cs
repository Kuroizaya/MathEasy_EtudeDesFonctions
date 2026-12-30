using MathEasy_EtudeDesFonctions.Data;
using MathEasy_EtudeDesFonctions.Models;
using Microsoft.EntityFrameworkCore;

namespace MathEasy_EtudeDesFonctions.Services;

public class ExerciceService(IDbContextFactory<MathEasyDbContext> factory)
{
    public async Task<List<Etudiant>> EtudiantsAsync()
    {
        await using var db = await factory.CreateDbContextAsync();
        return await db.Etudiants.AsNoTracking().OrderBy(e => e.Nom).ToListAsync();
    }

    public async Task<List<Chapitre>> ChapitresAsync()
    {
        await using var db = await factory.CreateDbContextAsync();
        return await db.Chapitres.AsNoTracking()
            .Include(c => c.Exercices).OrderBy(c => c.ChapitreId).ToListAsync();
    }

    public async Task<List<Tentative>> HistoriqueAsync(int etudiantId)
    {
        await using var db = await factory.CreateDbContextAsync();
        return await db.Tentatives.AsNoTracking().Include(t => t.Chapitre)
            .Where(t => t.EtudiantId == etudiantId)
            .OrderByDescending(t => t.DateTentative).Take(10).ToListAsync();
    }

    /// <summary>Corrige les réponses et enregistre la tentative avec son score sur 100.</summary>
    public async Task<Tentative> SoumettreAsync(
        int etudiantId, int chapitreId, IReadOnlyDictionary<int, string> reponses)
    {
        await using var db = await factory.CreateDbContextAsync();
        var exercices = await db.Exercices.Where(e => e.ChapitreId == chapitreId).ToListAsync();
        if (exercices.Count == 0)
            throw new InvalidOperationException("Ce chapitre ne contient aucun exercice.");

        var tentative = new Tentative
        {
            EtudiantId = etudiantId,
            ChapitreId = chapitreId,
            Reponses = exercices.Select(e =>
            {
                string donnee = reponses.GetValueOrDefault(e.ExerciceId, "").Trim();
                return new Reponse
                {
                    ExerciceId = e.ExerciceId,
                    ReponseDonnee = donnee,
                    EstCorrecte = Normaliser(donnee) == Normaliser(e.ReponseCorrecte)
                };
            }).ToList()
        };
        tentative.Score = Math.Round(100m * tentative.Reponses.Count(r => r.EstCorrecte) / exercices.Count, 2);

        db.Tentatives.Add(tentative);
        await db.SaveChangesAsync();
        return tentative;
    }

    // "2 X" et "2x", "0,5" et "0.5" sont la même réponse.
    private static string Normaliser(string s) =>
        s.Replace(" ", "").Replace(',', '.').ToLowerInvariant();
}
