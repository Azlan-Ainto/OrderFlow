using OrderFlow.Core;
using OrderFlow.Daten;

namespace OrderFlow.Tests;

public class KundenRepositoryInDateiTests
    : KundenRepositoryVertrag, IDisposable
{
    readonly string pfad = Path.Combine(
        Path.GetTempPath(), $"kunden-{Guid.NewGuid()}.json");

    protected override IKundenRepository Erstelle() =>
        new KundenRepositoryInDatei(pfad);

    [Fact]
    public void Ein_Umzug_uebersteht_den_Neustart()
    {
        Adresse neu = new("Neuer Weg 7", "00001", "Neustadt");
        IKundenRepository vorher = Erstelle();
        Kunde kunde = Testdaten.NeuerKunde(anzahlAuftraege: 3);
        vorher.FuegeHinzu(kunde);
        kunde.ZieheUm(neu);
        vorher.Aktualisiere(kunde);

        // Ein zweites Objekt mit derselben Datei ist wie ein Neustart.
        Kunde geladen = Erstelle().Finde(kunde.Kundennummer)!;

        Assert.Equal(neu, geladen.Adresse);
        Assert.Equal(3, geladen.AnzahlAuftraege);
    }

    // Läuft nach jedem Test, auch nach einem gescheiterten.
    public void Dispose() => File.Delete(pfad);
}
