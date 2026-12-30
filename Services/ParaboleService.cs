using System.Globalization;
using System.Text;

namespace MathEasy_EtudeDesFonctions.Services;

public record PointValeur(string X, string Y);

public record EtudeParabole(
    string Expression, string Alpha, string Beta, bool VersLeHaut, string Ouverture,
    string Extremum, string Variations, string FormeCanonique,
    IReadOnlyList<PointValeur> Valeurs, string Svg);

/// <summary>Logique de l'ancien EtudeParabolique.cshtml.cs.</summary>
public static class ParaboleService
{
    /// <returns>L'étude de f(x) = ax² + bx + c, ou null si a = 0.</returns>
    public static EtudeParabole? Etudier(double a, double b, double c)
    {
        if (a == 0) return null;

        double F(double x) => a * x * x + b * x + c;

        double alpha = -b / (2 * a);
        double beta = F(alpha);
        bool haut = a > 0;
        string sa = Format(alpha), sb = Format(beta);

        return new EtudeParabole(
            Expression: $"f(x) = {Format(a)}x² {Terme(b, "x")} {Terme(c, "")}",
            Alpha: sa,
            Beta: sb,
            VersLeHaut: haut,
            Ouverture: haut ? "Vers le haut (a > 0)." : "Vers le bas (a < 0).",
            Extremum: $"{(haut ? "Minimum" : "Maximum")} égal à {sb} atteint en x = {sa}.",
            Variations: haut
                ? $"Décroissante sur ]−∞ ; {sa}], puis croissante sur [{sa} ; +∞[."
                : $"Croissante sur ]−∞ ; {sa}], puis décroissante sur [{sa} ; +∞[.",
            FormeCanonique: $"f(x) = {Format(a)}(x − ({sa}))² + ({sb})",
            Valeurs: Enumerable.Range(-5, 11)
                .Select(i => new PointValeur(Format(alpha + i), Format(F(alpha + i))))
                .ToList(),
            Svg: Dessiner(F, alpha, beta));
    }

    private static string Format(double v) => v.ToString("0.##", CultureInfo.CurrentCulture);

    private static string Terme(double v, string variable) =>
        $"{(v >= 0 ? "+" : "−")} {Format(Math.Abs(v))}{variable}";

    private static string Dessiner(Func<double, double> f, double alpha, double beta)
    {
        const double gauche = 60, droite = 750, haut = 35, bas = 455;
        double xmin = alpha - 5, xmax = alpha + 5;

        var points = Enumerable.Range(0, 501)
            .Select(i => xmin + (xmax - xmin) * i / 500.0)
            .Select(x => (x, y: f(x)))
            .ToList();

        double ymin = points.Min(p => p.y), ymax = points.Max(p => p.y);
        double marge = (ymax - ymin) * 0.12;
        ymin -= marge;
        ymax += marge;

        double X(double x) => gauche + (x - xmin) * (droite - gauche) / (xmax - xmin);
        double Y(double y) => bas - (y - ymin) * (bas - haut) / (ymax - ymin);

        var inv = CultureInfo.InvariantCulture;
        var svg = new StringBuilder("<svg xmlns='http://www.w3.org/2000/svg' width='100%' viewBox='0 0 800 500'>");
        svg.Append("<rect width='800' height='500' fill='white'/>");

        for (int i = 0; i <= 10; i++)
        {
            double x = xmin + (xmax - xmin) * i / 10.0;
            svg.Append(inv, $"<line x1='{X(x):F2}' y1='{haut}' x2='{X(x):F2}' y2='{bas}' stroke='#e5e7eb'/>");
            svg.Append(inv, $"<text x='{X(x):F2}' y='478' text-anchor='middle' font-size='11' fill='#374151'>{Format(x)}</text>");
        }

        for (int i = 0; i <= 8; i++)
        {
            double y = ymin + (ymax - ymin) * i / 8.0;
            svg.Append(inv, $"<line x1='{gauche}' y1='{Y(y):F2}' x2='{droite}' y2='{Y(y):F2}' stroke='#e5e7eb'/>");
            svg.Append(inv, $"<text x='35' y='{Y(y) + 4:F2}' text-anchor='middle' font-size='11' fill='#374151'>{Format(y)}</text>");
        }

        if (ymin <= 0 && ymax >= 0)
            svg.Append(inv, $"<line x1='{gauche}' y1='{Y(0):F2}' x2='{droite}' y2='{Y(0):F2}' stroke='#111827' stroke-width='2'/>");
        if (xmin <= 0 && xmax >= 0)
            svg.Append(inv, $"<line x1='{X(0):F2}' y1='{haut}' x2='{X(0):F2}' y2='{bas}' stroke='#111827' stroke-width='2'/>");

        svg.Append(inv, $"<line x1='{X(alpha):F2}' y1='{haut}' x2='{X(alpha):F2}' y2='{bas}' stroke='#d97706' stroke-width='2' stroke-dasharray='7 5'/>");
        svg.Append(inv, $"<text x='{X(alpha) + 8:F2}' y='{haut + 18}' fill='#d97706' font-size='14'>x = α</text>");

        svg.Append("<path fill='none' stroke='#2563eb' stroke-width='3' d='M");
        svg.Append(string.Join(" L", points.Select(p => string.Create(inv, $" {X(p.x):F2} {Y(p.y):F2}"))));
        svg.Append("'/>");

        svg.Append(inv, $"<circle cx='{X(alpha):F2}' cy='{Y(beta):F2}' r='5' fill='#dc2626'/>");
        svg.Append(inv, $"<text x='{X(alpha) + 10:F2}' y='{Y(beta) - 12:F2}' fill='#dc2626' font-size='14' font-weight='bold'>Ω({Format(alpha)} ; {Format(beta)})</text>");
        svg.Append("<text x='755' y='490' font-size='14'>x</text><text x='12' y='22' font-size='14'>y = f(x)</text></svg>");
        return svg.ToString();
    }
}
