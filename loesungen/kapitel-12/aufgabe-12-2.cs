#:package xunit.v3@4.0.4

// Aufgabe 12.2: Zwei versteckte Fehler
// Gegen den Code aus dem Buch schlagen zwei Zeilen fehl:
//   200 €, normal:  Es kamen 6,90 € heraus, weil dort ">" stand.
//   250 €, Express: Es kamen 0 € heraus, weil der Zuschlag verloren ging.
using Xunit;

public class VersandTests
{
    [Theory]
    [InlineData(199.99, false, 6.90)]
    [InlineData(200, false, 0)]
    [InlineData(100, true, 16.90)]
    [InlineData(250, true, 10)]
    public void Versandkosten_folgen_der_Regel(
        decimal warenwert, bool express, decimal erwartet)
    {
        Assert.Equal(erwartet, Versand.BerechneKosten(warenwert, express));
    }
}

static class Versand
{
    public static decimal BerechneKosten(decimal warenwert, bool express)
    {
        decimal kosten = warenwert >= 200m ? 0m : 6.90m;
        return express ? kosten + 10m : kosten;
    }
}
