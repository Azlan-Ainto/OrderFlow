using OrderFlow.Core;
using OrderFlow.Daten;

namespace OrderFlow.Tests;

public class KundenRepositoryInDatenbankTests
    : KundenRepositoryVertrag, IDisposable
{
    readonly Testdatenbank datenbank = new();

    protected override IKundenRepository Erstelle() =>
        new KundenRepositoryInDatenbank(datenbank.NeuerKontext());

    [Fact]
    public async Task Ein_Umzug_uebersteht_den_Neustart()
    {
        Adresse neu = new("Neuer Weg 7", "00001", "Neustadt");
        IKundenRepository vorher = Erstelle();
        Kunde kunde = Testdaten.NeuerKunde(anzahlAuftraege: 3);
        await vorher.FuegeHinzuAsync(kunde);
        kunde.ZieheUm(neu);
        await vorher.AktualisiereAsync(kunde);

        Kunde? geladen =
            await Erstelle().FindeAsync(kunde.Kundennummer);

        Assert.Equal(neu, geladen?.Adresse);
        Assert.Equal(3, geladen?.AnzahlAuftraege);
    }

    public void Dispose() => datenbank.Dispose();
}
