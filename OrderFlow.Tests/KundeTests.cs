using OrderFlow.Core;

namespace OrderFlow.Tests;

public class KundeTests
{
    [Theory]
    [InlineData(2, 0.02)]
    [InlineData(3, 0.05)]
    public void Ab_drei_Auftraegen_gibt_es_den_Treuebonus(
        int anzahlAuftraege, decimal erwartet)
    {
        Kunde kunde =
            Testdaten.NeuerKunde(anzahlAuftraege: anzahlAuftraege);

        Assert.Equal(
            erwartet, kunde.Rabattregel.BerechneRabattsatz(menge: 10));
    }

    [Fact]
    public void Eine_Kundennummer_laesst_sich_nicht_aendern()
    {
        Kunde kunde = Testdaten.NeuerKunde();
        kunde.WeiseNummerZu(10001);

        Assert.Throws<InvalidOperationException>(
            () => kunde.WeiseNummerZu(10002));
    }

    [Fact]
    public void Die_Zahl_der_Auftraege_wird_nie_negativ()
    {
        Kunde kunde = Testdaten.NeuerKunde(anzahlAuftraege: 0);

        Assert.Throws<InvalidOperationException>(kunde.VermerkeStorno);
    }
}
