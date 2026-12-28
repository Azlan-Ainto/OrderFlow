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
}
