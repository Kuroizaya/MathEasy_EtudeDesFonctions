using MathEasy_EtudeDesFonctions.Components;
using MathEasy_EtudeDesFonctions.Data;
using MathEasy_EtudeDesFonctions.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Avant : AddRazorPages(). Maintenant : composants Blazor en mode serveur.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddDbContextFactory<MathEasyDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("MathEasyDB")));

builder.Services.AddScoped<ExerciceService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
    app.UseHttpsRedirection();
}

app.UseStaticFiles();
app.UseAntiforgery();

// Avant : MapRazorPages().
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
