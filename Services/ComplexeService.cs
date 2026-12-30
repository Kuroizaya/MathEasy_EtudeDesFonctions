using System.Globalization;
using System.Text;

namespace MathEasy_EtudeDesFonctions.Services;

public record EtudeComplexe(
    string FormeAlgebrique, string PartieReelle, string PartieImaginaire, string Conjugue,
    string Module, string Produit, string Argument, string FormeTrigonometrique, string Svg);

/// <summary>Logique de l'ancien NombresComplexes.cshtml.cs et de son script canvas.</summary>
public static class ComplexeService
{
    public static EtudeComplexe Etudier(double x, double y)
    {
        double module = Math.Sqrt(x * x + y * y);
        double theta = Math.Atan2(y, x);
        bool nul = x == 0 && y == 0;

        return new EtudeComplexe(
            FormeAlgebrique: FormatComplexe(x, y),
            PartieReelle: Format(x),
            PartieImaginaire: Format(y),
            Conjugue: FormatComplexe(x, -y),
            Module: Format(module),
            Produit: Format(x * x + y * y),
            Argument: nul ? "non défini" : $"{Format(theta)} rad = {Format(theta * 180 / Math.PI)}°",
            FormeTrigonometrique: nul
                ? "non définie (z = 0)"
                : $"{Format(module)} (cos({Format(theta)}) + i sin({Format(theta)}))",
            Svg: Dessiner(x, y, module, theta));
    }

    private static string Format(double v) => v.ToString("0.####", CultureInfo.InvariantCulture);

    private static string FormatComplexe(double re, double im)
    {
        if (im == 0) return Format(re);

        string i = Math.Abs(im) == 1 ? "i" : Format(Math.Abs(im)) + "i";
        if (re == 0) return im < 0 ? "-" + i : i;
        return $"{Format(re)} {(im < 0 ? "-" : "+")} {i}";
    }

    private static string Dessiner(double re, double im, double module, double theta)
    {
        const double w = 720, h = 520, marge = 58, ox = w / 2, oy = h / 2;

        double limite = Math.Ceiling(Math.Max(Math.Max(Math.Abs(re), Math.Abs(im)), 4) * 1.25);
        double unite = (h - 2 * marge) / (2 * limite);
        double pas = Math.Ceiling(limite / 10); // au plus ~20 graduations, même pour de grandes valeurs

        double X(double v) => ox + v * unite;
        double Y(double v) => oy - v * unite;
        double mx = X(re), my = Y(im);

        var inv = CultureInfo.InvariantCulture;
        var svg = new StringBuilder("<svg xmlns='http://www.w3.org/2000/svg' width='100%' viewBox='0 0 720 520' font-family='Arial' font-size='13'>");
        svg.Append("<defs>");
        svg.Append("<marker id='axe' markerWidth='10' markerHeight='10' refX='8' refY='4' orient='auto'><path d='M0 0 L9 4 L0 8 Z' fill='#111827'/></marker>");
        svg.Append("</defs><rect width='720' height='520' fill='white'/>");

        for (double k = -Math.Floor(limite / pas) * pas; k <= limite; k += pas)
        {
            svg.Append(inv, $"<line x1='{X(k):F2}' y1='29' x2='{X(k):F2}' y2='491' stroke='#e5e7eb'/>");
            svg.Append(inv, $"<line x1='29' y1='{Y(k):F2}' x2='691' y2='{Y(k):F2}' stroke='#e5e7eb'/>");
            if (k != 0)
            {
                svg.Append(inv, $"<text x='{X(k):F2}' y='{oy + 19}' text-anchor='middle' fill='#374151'>{k}</text>");
                svg.Append(inv, $"<text x='{ox - 10}' y='{Y(k) + 4:F2}' text-anchor='end' fill='#374151'>{k}</text>");
            }
        }

        svg.Append(inv, $"<line x1='29' y1='{oy}' x2='691' y2='{oy}' stroke='#111827' stroke-width='2' marker-end='url(#axe)'/>");
        svg.Append(inv, $"<line x1='{ox}' y1='491' x2='{ox}' y2='29' stroke='#111827' stroke-width='2' marker-end='url(#axe)'/>");
        svg.Append(inv, $"<text x='650' y='{oy - 12}' font-weight='bold'>Re(z)</text><text x='{ox + 12}' y='34' font-weight='bold'>Im(z)</text>");

        // Projections de M sur les axes
        svg.Append(inv, $"<path d='M{mx:F2} {oy} L{mx:F2} {my:F2} L{ox} {my:F2}' fill='none' stroke='#64748b' stroke-width='1.5' stroke-dasharray='6 5'/>");

        // Vecteur OM, dont la longueur est le module
        svg.Append(inv, $"<line x1='{ox}' y1='{oy}' x2='{mx:F2}' y2='{my:F2}' stroke='#f97316' stroke-width='4'/>");
        svg.Append(inv, $"<text x='{(ox + mx) / 2 + 10:F2}' y='{(oy + my) / 2 - 15:F2}' font-size='16' font-weight='bold' fill='#f97316'>|z| = {module:F2}</text>");

        if (module > 0)
        {
            const double r = 65;
            double ax = ox + r * Math.Cos(theta), ay = oy - r * Math.Sin(theta);
            double lx = ox + (r + 25) * Math.Cos(theta / 2), ly = oy - (r + 25) * Math.Sin(theta / 2);
            // |θ| ≤ π : toujours le petit arc ; sens trigonométrique si θ > 0.
            svg.Append(inv, $"<path d='M{ox + r} {oy} A{r} {r} 0 0 {(theta > 0 ? 0 : 1)} {ax:F2} {ay:F2}' fill='none' stroke='#16a34a' stroke-width='4'/>");
            svg.Append(inv, $"<text x='{lx:F2}' y='{ly:F2}' font-size='16' font-weight='bold' fill='#16a34a'>θ = {theta:F3} rad ({theta * 180 / Math.PI:F2}°)</text>");
        }

        svg.Append(inv, $"<circle cx='{mx:F2}' cy='{my:F2}' r='6' fill='#dc2626'/>");
        svg.Append(inv, $"<text x='{mx + 10:F2}' y='{my - 12:F2}' font-size='16' font-weight='bold' fill='#dc2626'>M({re:0.##} ; {im:0.##})</text></svg>");
        return svg.ToString();
    }
}
