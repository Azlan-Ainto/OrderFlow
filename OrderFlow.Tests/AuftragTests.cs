using OrderFlow.Core;

namespace OrderFlow.Tests;

public class AuftragTests
{
    static readonly DateOnly Heute = new(2027, 1, 15);

    [Fact]
    public void Spaetere_Preisaenderung_laesst_den_Auftrag_unberuehrt()
    {
        Lagerartikel artikel = Testdaten.NeuerArtikel(preis: 10m);
        Auftrag auftrag = new(Testdaten.NeuerKunde(), Heute);
        auftrag.FuegeHinzu(artikel, 2);

        artikel.AenderePreis(99m);

        Assert.Equal(20m, auftrag.Nettosumme);
    }

    [Fact]
    public void Fehlende_Ware_erzeugt_keine_Position()
    {
        Lagerartikel artikel = Testdaten.NeuerArtikel(bestand: 1);
        Auftrag auftrag = new(Testdaten.NeuerKunde(), Heute);

        Assert.Throws<BestandNichtAusreichendException>(
            () => auftrag.FuegeHinzu(artikel, 2));

        Assert.Empty(auftrag.Positionen);
    }

    [Fact]
    public void Stornieren_bringt_die_Ware_zurueck()
    {
        Lagerartikel artikel = Testdaten.NeuerArtikel(bestand: 100);
        Auftrag auftrag = new(Testdaten.NeuerKunde(), Heute);
        auftrag.FuegeHinzu(artikel, 30);

        auftrag.Storniere(Heute);

        Assert.Equal(100, artikel.Bestand);
        Assert.Equal(Heute, auftrag.StorniertAm);
    }

    [Fact]
    public void Zweimal_stornieren_bringt_die_Ware_nur_einmal()
    {
        Lagerartikel artikel = Testdaten.NeuerArtikel(bestand: 100);
        Auftrag auftrag = new(Testdaten.NeuerKunde(), Heute);
        auftrag.FuegeHinzu(artikel, 30);
        auftrag.Storniere(Heute);

        Assert.Throws<GeschaeftsregelException>(
            () => auftrag.Storniere(Heute));

        Assert.Equal(100, artikel.Bestand);
    }

    [Fact]
    public void Arbeitszeit_laesst_sich_stornieren()
    {
        Auftrag auftrag = new(Testdaten.NeuerKunde(), Heute);
        auftrag.FuegeHinzu(new Dienstleistung("D-1", "Montage", 58m), 4);

        auftrag.Storniere(Heute);

        Assert.True(auftrag.IstStorniert);
    }
}
