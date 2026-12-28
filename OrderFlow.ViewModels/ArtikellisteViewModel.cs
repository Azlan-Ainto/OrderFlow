using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.DependencyInjection;
using OrderFlow.Core;

namespace OrderFlow.ViewModels;

// Was die Artikelseite zeigt und was sie kann. Keine Zeile hier weiß,
// ob davor ein Handy, ein Fenster oder ein Test sitzt.
public partial class ArtikellisteViewModel(
    IServiceScopeFactory arbeitsgaenge) : ObservableObject
{
    IReadOnlyCollection<Artikel> alleArtikel = [];

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Treffer))]
    public partial string Suchtext { get; set; } = "";

    public IReadOnlyList<Artikel> Treffer =>
        alleArtikel
            .Where(artikel => artikel.Bezeichnung.Contains(
                Suchtext, StringComparison.CurrentCultureIgnoreCase))
            .ToList();

    [RelayCommand]
    async Task LadeAsync()
    {
        // Ein Arbeitsgang wie im Hauptmenü aus Kapitel 14
        await using AsyncServiceScope arbeitsgang =
            arbeitsgaenge.CreateAsyncScope();
        alleArtikel = await arbeitsgang.ServiceProvider
            .GetRequiredService<IArtikelRepository>()
            .LadeAlleAsync();
        OnPropertyChanged(nameof(Treffer));
    }
}
