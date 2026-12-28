using Microsoft.Extensions.Logging.Abstractions;
using OrderFlow.Core;
using OrderFlow.Daten;

namespace OrderFlow.Tests;

public class AuftragsverwaltungTests
{
    readonly KundenRepositoryImSpeicher kunden = new();
    readonly AuftragRepositoryImSpeicher auftraege = new();
    readonly Auftragsverwaltung verwaltung;

    // xUnit baut für jeden Test ein neues Objekt dieser Klasse. Kein
    // Test sieht deshalb, was ein anderer hinterlassen hat.
    public AuftragsverwaltungTests()
    {
        FesteUhr uhr = new(new(2027, 1, 15, 8, 0, 0, TimeSpan.Zero));
        verwaltung = new(auftraege, kunden,
            new ArtikelRepositoryImSpeicher(), uhr,
            NullLogger<Auftragsverwaltung>.Instance);
    }

    [Fact]
    public void Ein_neuer_Auftrag_traegt_das_Datum_von_heute()
    {
        Auftrag auftrag = verwaltung.Beginne(NeuerKunde());

        Assert.Equal(new DateOnly(2027, 1, 15), auftrag.Datum);
    }

    [Fact]
    public void Annehmen_vergibt_eine_Nummer_und_zaehlt_mit()
    {
        Kunde kunde = NeuerKunde();
        Auftrag auftrag = verwaltung.Beginne(kunde);
        auftrag.FuegeHinzu(Testdaten.NeuerArtikel(), 1);

        verwaltung.NimmAn(auftrag);

        Assert.Equal(1001, auftrag.Auftragsnummer);
        Assert.Equal(1, kunde.AnzahlAuftraege);
        Assert.Same(auftrag, Assert.Single(auftraege.LadeAlle()));
    }

    [Fact]
    public void Ein_leerer_Auftrag_wird_abgelehnt()
    {
        Auftrag auftrag = verwaltung.Beginne(NeuerKunde());

        Assert.Throws<GeschaeftsregelException>(
            () => verwaltung.NimmAn(auftrag));

        Assert.Empty(auftraege.LadeAlle());
    }

    Kunde NeuerKunde()
    {
        Kunde kunde = Testdaten.NeuerKunde();
        kunden.FuegeHinzu(kunde);
        return kunde;
    }
}
