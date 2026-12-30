# MathEasy : Razor Pages vers Blazor Server

Migration du projet [HatimOA/MathEasy_EtudeDesFonctions](https://github.com/HatimOA/MathEasy_EtudeDesFonctions).

| Razor Pages | Blazor Server |
|---|---|
| `Pages/*.cshtml` | `Components/Pages/*.razor` |
| `*.cshtml.cs` (PageModel) | `Services/*.cs` (calculs) et `@code` (interactions) |
| `Pages/Shared/Layout.cshtml` | `Components/Layout/MainLayout.razor` |
| `<form method="post">` + rechargement | `@bind` et `@onclick` via SignalR |
| Canvas JavaScript (plan complexe) | SVG généré en C# |
| `AddRazorPages` / `MapRazorPages` | `AddRazorComponents` / `MapRazorComponents<App>` |

Les adresses des pages d'origine sont conservées. La page `/Exercices` est nouvelle et utilise MathEasyDB.

## Lancer

1. Exécuter `Database/MathEasyDB.sql` dans SQL Server.
2. Adapter la chaîne `MathEasyDB` de `appsettings.json` si le serveur n'est pas LocalDB
   (exemple : `Server=localhost\\SQLEXPRESS;...`).
3. `dotnet run`, puis ouvrir http://localhost:5023

Les calculatrices fonctionnent sans base de données. Seule la page Exercices en a besoin.
