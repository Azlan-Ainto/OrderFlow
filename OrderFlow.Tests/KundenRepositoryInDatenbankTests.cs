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
    public void Ein_Umzug_uebersteht_den_Neustart()
    {
        Adresse neu = new("Neuer Weg 7", "00001", "Neustadt");
        IKundenRepository vorher = Erstelle();
        Kunde kunde = Testdaten.NeuerKunde(anzahlAuftraege: 3);
        vorher.FuegeHinzu(kunde);
        kunde.ZieheUm(neu);
        vorher.Aktualisiere(kunde);

        Kunde geladen = Erstelle().Finde(kunde.Kundennummer)!;

        Assert.Equal(neu, geladen.Adresse);
        Assert.Equal(3, geladen.AnzahlAuftraege);
    }

    public void Dispose() => datenbank.Dispose();
}
