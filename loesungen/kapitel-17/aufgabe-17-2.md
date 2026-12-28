# Aufgabe 17.2: Kunden suchen

`KundensucheViewModel.cs` in `OrderFlow.ViewModels`:

```csharp
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.DependencyInjection;
using OrderFlow.Core;

namespace OrderFlow.ViewModels;

public partial class KundensucheViewModel(
    IServiceScopeFactory arbeitsgaenge) : ObservableObject
{
    [ObservableProperty]
    public partial string Suchtext { get; set; } = "";

    [ObservableProperty]
    public partial IReadOnlyCollection<Kunde> Treffer
        { get; private set; } = [];

    [RelayCommand]
    async Task SucheAsync()
    {
        await using AsyncServiceScope arbeitsgang =
            arbeitsgaenge.CreateAsyncScope();
        Treffer = await arbeitsgang.ServiceProvider
            .GetRequiredService<IKundenRepository>()
            .SucheAsync(Suchtext);
    }
}
```

Hier filtert die Datenbank und nicht das ViewModel. Deshalb ist
`Treffer` eine eigene Eigenschaft, die nach jeder Suche einen neuen Wert
bekommt.

Der Test:

```csharp
using Microsoft.Extensions.DependencyInjection;
using OrderFlow.Core;
using OrderFlow.Daten;
using OrderFlow.ViewModels;

namespace OrderFlow.Tests;

public class KundensucheViewModelTests
{
    [Fact]
    public async Task Die_Suche_fuellt_die_Trefferliste()
    {
        KundenRepositoryImSpeicher kunden = new();
        await kunden.FuegeHinzuAsync(Testdaten.NeuerKunde("Berg"));
        await kunden.FuegeHinzuAsync(Testdaten.NeuerKunde("Yilmaz"));
        KundensucheViewModel suche = new(new ServiceCollection()
            .AddSingleton<IKundenRepository>(kunden)
            .BuildServiceProvider()
            .GetRequiredService<IServiceScopeFactory>());

        suche.Suchtext = "berg";
        await suche.SucheCommand.ExecuteAsync(null);

        Assert.Equal("Berg", Assert.Single(suche.Treffer).Name);
    }
}
```
