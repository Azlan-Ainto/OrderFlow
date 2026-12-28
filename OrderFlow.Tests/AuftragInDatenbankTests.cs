using Microsoft.Extensions.Logging.Abstractions;
using OrderFlow.Core;
using OrderFlow.Daten;

namespace OrderFlow.Tests;

public class AuftragInDatenbankTests : IDisposable
{
    readonly Testdatenbank datenbank = new();

    public AuftragInDatenbankTests()
    {
        using OrderFlowKontext kontext = datenbank.NeuerKontext();
        new KundenRepositoryInDatenbank(kontext)
            .FuegeHinzu(Testdaten.NeuerKunde());
        new ArtikelRepositoryInDatenbank(kontext).VersucheHinzufuegen(
            Testdaten.NeuerArtikel("A-1", preis: 4.99m, bestand: 100));
    }

    [Fact]
    public void Auftrag_Zaehler_und_Bestand_werden_gemeinsam_gespeichert()
    {
        using (OrderFlowKontext kontext = datenbank.NeuerKontext())
        {
            Auftrag auftrag = BeginneAuftrag(kontext, menge: 50);
            NeueVerwaltung(kontext).NimmAn(auftrag);
        }

        using OrderFlowKontext danach = datenbank.NeuerKontext();
        Auftrag geladen = Assert.Single(
            new AuftragRepositoryInDatenbank(danach).LadeAlle());
        Auftragsposition position = Assert.Single(geladen.Positionen);

        Assert.Equal(1001, geladen.Auftragsnummer);
        Assert.Equal(1, geladen.Kunde.AnzahlAuftraege);
        Assert.Equal(4.99m, position.Einzelpreis);
        Assert.Equal(0.05m, position.Rabattsatz);
        Assert.Equal(50, LadeArtikel(danach).Bestand);
    }

    [Fact]
    public void Ein_abgebrochener_Auftrag_hinterlaesst_keine_Spuren()
    {
        using (OrderFlowKontext kontext = datenbank.NeuerKontext())
        {
            BeginneAuftrag(kontext, menge: 50);
        }

        using OrderFlowKontext danach = datenbank.NeuerKontext();
        Assert.Equal(100, LadeArtikel(danach).Bestand);
    }

    [Fact]
    public void Zwei_Plaetze_ueberschreiben_sich_nicht_gegenseitig()
    {
        using OrderFlowKontext buero = datenbank.NeuerKontext();
        using OrderFlowKontext lager = datenbank.NeuerKontext();
        Lagerartikel imBuero = LadeArtikel(buero);
        Lagerartikel imLager = LadeArtikel(lager);

        imBuero.Entnehme(60);
        buero.Sichere();
        imLager.Entnehme(60);

        Assert.Throws<GeschaeftsregelException>(lager.Sichere);
    }

    static Lagerartikel LadeArtikel(OrderFlowKontext kontext) =>
        (Lagerartikel)new ArtikelRepositoryInDatenbank(kontext)
            .Finde("A-1")!;

    static Auftrag BeginneAuftrag(OrderFlowKontext kontext, int menge)
    {
        Kunde kunde =
            new KundenRepositoryInDatenbank(kontext).Finde(10001)!;
        Auftrag auftrag = NeueVerwaltung(kontext).Beginne(kunde);
        auftrag.FuegeHinzu(LadeArtikel(kontext), menge);
        return auftrag;
    }

    static Auftragsverwaltung NeueVerwaltung(OrderFlowKontext kontext) =>
        new(new AuftragRepositoryInDatenbank(kontext),
            new KundenRepositoryInDatenbank(kontext),
            new ArtikelRepositoryInDatenbank(kontext),
            TimeProvider.System,
            NullLogger<Auftragsverwaltung>.Instance);

    public void Dispose() => datenbank.Dispose();
}
