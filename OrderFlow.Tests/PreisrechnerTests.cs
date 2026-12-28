using OrderFlow.Core;

namespace OrderFlow.Tests;

public class PreisrechnerTests
{
    [Fact]
    public void Bruttosumme_enthaelt_Rabatt_und_Steuer()
    {
        // Arrange: Ausgangslage herstellen
        decimal nettopreis = 4.99m;
        int menge = 20;
        decimal rabattsatz = 0.02m;

        // Act: genau eine Sache tun
        decimal bruttosumme = Preisrechner.BerechneBruttosumme(
            nettopreis, menge, rabattsatz);

        // Assert: Ergebnis prüfen
        Assert.Equal(116.38m, bruttosumme);
    }

    [Theory]
    [InlineData(1.50, 0.29)]  // genau 0,285, also aufrunden
    [InlineData(1.00, 0.19)]
    [InlineData(0.02, 0.00)]  // 0,0038, also abrunden
    [InlineData(0, 0)]
    public void Steuer_wird_auf_ganze_Cent_gerundet(
        decimal nettosumme, decimal erwartet)
    {
        Assert.Equal(erwartet, Preisrechner.BerechneSteuer(nettosumme));
    }
}
