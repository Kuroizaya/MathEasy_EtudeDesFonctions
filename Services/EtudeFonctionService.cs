using System.Globalization;
using System.Text;

namespace MathEasy_EtudeDesFonctions.Services;

public record FonctionEtudiee(string Code, string Nom, string Domaine, string Parite, Func<double, double> F);

/// <summary>Logique de l'ancien EtudeFonction.cshtml.cs, sans dépendance à l'interface.</summary>
public static class EtudeFonctionService
{
    private const string Reels = "Domaine de définition : R";
    private const string Paire = "La fonction est PAIRE.";
    private const string Impaire = "La fonction est IMPAIRE.";
    private const string NiPaireNiImpaire = "La fonction n'est ni paire ni impaire.";

    public static readonly IReadOnlyList<FonctionEtudiee> Fonctions =
    [
        new("x2", "f(x) = x²", Reels, Paire, x => x * x),
        new("x3", "f(x) = x³", Reels, Impaire, x => x * x * x),
        new("x2plus1", "f(x) = x² + 1", Reels, Paire, x => x * x + 1),
        new("inverse", "f(x) = 1/x", "Domaine de définition : R \\ {0}", Impaire, x => 1 / x),
        new("sqrt", "f(x) = √x", "Domaine de définition : [0, +∞[", NiPaireNiImpaire, Math.Sqrt),
        new("sin", "f(x) = sin(x)", Reels, Impaire, Math.Sin),
        new("cos", "f(x) = cos(x)", Reels, Paire, Math.Cos),
        new("abs", "f(x) = |x|", Reels, Paire, Math.Abs),
        new("x2plusx", "f(x) = x² + x", Reels, NiPaireNiImpaire, x => x * x + x)
    ];

    public static string Dessiner(FonctionEtudiee fonction)
    {
        const double xmin = -10, xmax = 10, ymin = -12, ymax = 12;

        static double X(double x) => 50 + (x - xmin) * 700 / (xmax - xmin);
        static double Y(double y) => 250 - y * 440 / (ymax - ymin);

        // Culture invariante : en français, "50,5" casserait les coordonnées SVG.
        var inv = CultureInfo.InvariantCulture;
        var svg = new StringBuilder("<svg xmlns='http://www.w3.org/2000/svg' width='100%' viewBox='0 0 800 500'>");
        svg.Append("<rect width='800' height='500' fill='white'/>");

        for (int i = -10; i <= 10; i++)
        {
            svg.Append(inv, $"<line x1='{X(i)}' y1='30' x2='{X(i)}' y2='470' stroke='#e5e7eb'/>");
            svg.Append(inv, $"<text x='{X(i)}' y='270' font-size='11' text-anchor='middle' fill='#374151'>{i}</text>");
        }

        for (int i = -10; i <= 10; i += 2)
        {
            svg.Append(inv, $"<line x1='50' y1='{Y(i):F2}' x2='750' y2='{Y(i):F2}' stroke='#e5e7eb'/>");
            svg.Append(inv, $"<text x='35' y='{Y(i) + 4:F2}' font-size='11' text-anchor='middle' fill='#374151'>{i}</text>");
        }

        svg.Append(inv, $"<line x1='50' y1='{Y(0)}' x2='750' y2='{Y(0)}' stroke='black' stroke-width='2'/>");
        svg.Append(inv, $"<line x1='{X(0)}' y1='30' x2='{X(0)}' y2='470' stroke='black' stroke-width='2'/>");
        svg.Append("<text x='760' y='255' font-size='16'>x</text><text x='410' y='20' font-size='16'>y = f(x)</text>");

        var trace = new StringBuilder();
        bool nouveauSegment = true;

        // Compteur entier : évite l'accumulation d'erreurs d'arrondi près de 0.
        for (int i = -500; i <= 500; i++)
        {
            double x = i / 50.0;
            double y = fonction.F(x);

            if (!double.IsFinite(y) || y < ymin || y > ymax)
            {
                nouveauSegment = true;
                continue;
            }

            trace.Append(inv, $"{(nouveauSegment ? 'M' : 'L')} {X(x):F2} {Y(y):F2} ");
            nouveauSegment = false;
        }

        svg.Append($"<path d='{trace}' fill='none' stroke='#2563eb' stroke-width='3' stroke-linejoin='round'/></svg>");
        return svg.ToString();
    }
}
