using Microsoft.Extensions.DependencyInjection;
using OrderFlow.Core;
using OrderFlow.Daten;
using OrderFlow.ViewModels;

namespace OrderFlow.Tests;

// Prüft eine Bildschirmseite, ohne dass es einen Bildschirm gibt.
public class ArtikellisteViewModelTests : IAsyncLifetime
{
    readonly ArtikelRepositoryImSpeicher sortiment = new();
    readonly ArtikellisteViewModel liste;

    public ArtikellisteViewModelTests()
    {
        ServiceProvider anbieter = new ServiceCollection()
            .AddSingleton<IArtikelRepository>(sortiment)
            .BuildServiceProvider();
        liste = new(anbieter.GetRequiredService<IServiceScopeFactory>());
    }

    public async Task InitializeAsync()
    {
        await sortiment.VersucheHinzufuegenAsync(
            new Lagerartikel("A-1", "Kabel", 39.90m, 5));
        await sortiment.VersucheHinzufuegenAsync(
            new Dienstleistung("D-1", "Montage", 58.50m));
        await liste.LadeCommand.ExecuteAsync(null);
    }

    [Fact]
    public void Ohne_Suchtext_erscheint_alles()
    {
        Assert.Equal(2, liste.Treffer.Count);
    }

    [Fact]
    public void Der_Suchtext_filtert_sofort_und_sagt_Bescheid()
    {
        Assert.PropertyChanged(liste, "Treffer",
            () => liste.Suchtext = "kabel");

        Assert.Equal(
            "Kabel", Assert.Single(liste.Treffer).Bezeichnung);
    }

    public Task DisposeAsync() => Task.CompletedTask;
}
