// Responsable : Personne 4 (Interface Blazor)

using Embervault.Web.Components;
using Embervault.Web.Services;

var builder = WebApplication.CreateBuilder(args);

// Blazor en mode "Interactive Server" : le code C# tourne sur le serveur.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Une partie par joueur connecté (une instance par onglet du navigateur).
builder.Services.AddScoped<ServicePartie>();

var app = builder.Build();

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
