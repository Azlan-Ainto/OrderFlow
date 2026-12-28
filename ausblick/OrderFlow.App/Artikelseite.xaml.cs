using OrderFlow.ViewModels;

namespace OrderFlow.App;

public partial class Artikelseite : ContentPage
{
    readonly ArtikellisteViewModel liste;

    public Artikelseite(ArtikellisteViewModel liste)
    {
        InitializeComponent();
        BindingContext = this.liste = liste;
    }

    // Die Ausnahme von der Regel aus Kapitel 15: MAUI ruft diese
    // Methode auf und wartet nicht. Deshalb bleibt nur "async void".
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await liste.LadeCommand.ExecuteAsync(null);
    }
}
