using OrderFlow.Core;

namespace OrderFlow.Tests;

public class AuswertungTests
{
    readonly Kunde berg = Testdaten.NeuerKunde("Berg");
    readonly Kunde yilmaz = Testdaten.NeuerKunde("Yilmaz");
    readonly List<Auftrag> auftraege;

    public AuswertungTests() => auftraege =
    [
        NeuerAuftrag(yilmaz, new(2027, 1, 7), menge: 1),
        NeuerAuftrag(berg, new(2026, 12, 31), menge: 2),
        NeuerAuftrag(berg, new(2026, 12, 1), menge: 3)
    ];

    [Fact]
    public void Monate_stehen_in_zeitlicher_Reihenfolge()
    {
        List<Monatsumsatz> umsaetze =
            Auswertung.ErmittleMonatsumsaetze(auftraege);

        Assert.Equal(
            [
                new Monatsumsatz(new(2026, 12, 1), 2, 50m),
                new Monatsumsatz(new(2027, 1, 1), 1, 10m)
            ],
            umsaetze);
    }

    [Fact]
    public void Der_umsatzstaerkste_Kunde_steht_oben()
    {
        Kundenumsatz erster =
            Auswertung.ErmittleTopKunden(auftraege, anzahl: 1).Single();

        Assert.Same(berg, erster.Kunde);
        Assert.Equal(50m, erster.Nettosumme);
    }

    [Fact]
    public void Ohne_Auftraege_ist_die_Auswertung_leer()
    {
        Assert.Empty(Auswertung.ErmittleMonatsumsaetze([]));
        Assert.Empty(Auswertung.ErmittleTopKunden([], anzahl: 3));
        Assert.Empty(Auswertung.ErmittleArtikelabsatz([]));
    }

    [Fact]
    public void Stornierte_Auftraege_sind_kein_Umsatz()
    {
        Auftrag storniert =
            NeuerAuftrag(berg, new(2026, 12, 24), menge: 7);
        storniert.Storniere(new(2026, 12, 28));
        auftraege.Add(storniert);

        Assert.Equal(50m, Auswertung
            .ErmittleMonatsumsaetze(auftraege)[0].Nettosumme);
        Assert.Equal(50m, Auswertung
            .ErmittleTopKunden(auftraege, anzahl: 1)[0].Nettosumme);
        Assert.Equal(6, Auswertung
            .ErmittleArtikelabsatz(auftraege).Sum(zeile => zeile.Menge));
    }

    static Auftrag NeuerAuftrag(Kunde kunde, DateOnly datum, int menge)
    {
        Auftrag auftrag = new(kunde, datum);
        auftrag.FuegeHinzu(Testdaten.NeuerArtikel(preis: 10m), menge);
        return auftrag;
    }
}
