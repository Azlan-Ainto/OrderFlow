using Microsoft.EntityFrameworkCore;
using OrderFlow.Core;
using OrderFlow.Daten;
using OrderFlow.ViewModels;

namespace OrderFlow.App;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        MauiAppBuilder app = MauiApp.CreateBuilder();
        app.UseMauiApp<App>();

        // Dieselben Anmeldungen wie in der Program.cs der Konsole
        string datenbank = Path.Combine(
            FileSystem.AppDataDirectory, "orderflow.db");
        app.Services.AddSingleton(TimeProvider.System);
        app.Services.AddDbContext<OrderFlowKontext>(optionen =>
            optionen.UseSqlite($"Data Source={datenbank}"));
        app.Services.AddScoped<
            IArtikelRepository, ArtikelRepositoryInDatenbank>();
        app.Services.AddScoped<
            IKundenRepository, KundenRepositoryInDatenbank>();
        app.Services.AddScoped<
            IAuftragRepository, AuftragRepositoryInDatenbank>();
        app.Services.AddScoped<Auftragsverwaltung>();

        // Neu: Seiten statt Menüpunkte
        app.Services.AddTransient<ArtikellisteViewModel>();
        app.Services.AddTransient<Artikelseite>();

        MauiApp fertig = app.Build();
        Vorfuehrdaten.LegeAnWennLeer(fertig.Services);
        return fertig;
    }
}
