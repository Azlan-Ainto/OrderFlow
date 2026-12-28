#:project ../../OrderFlow.Core/OrderFlow.Core.csproj
#:package xunit.v3@4.0.4

// Aufgabe 12.1: Den Treuebonus testen
// Die Attrappe liefert immer denselben Satz. So hängt der Test nicht
// davon ab, ob der Mengenrabatt richtig rechnet.
using OrderFlow.Core;
using Xunit;

public class StammkundenrabattTests
{
    [Theory]
    [InlineData(0, 0.03)]
    [InlineData(0.10, 0.13)]
    public void Drei_Prozentpunkte_kommen_dazu(
        decimal grundsatz, decimal erwartet)
    {
        Stammkundenrabatt regel = new(new FesterRabatt(grundsatz));

        Assert.Equal(erwartet, regel.BerechneRabattsatz(menge: 1));
    }

    [Fact]
    public void Die_Menge_wird_an_die_Grundregel_weitergereicht()
    {
        FesterRabatt grundregel = new(0m);

        new Stammkundenrabatt(grundregel).BerechneRabattsatz(menge: 42);

        Assert.Equal(42, grundregel.LetzteMenge);
    }
}

class FesterRabatt(decimal satz) : IRabattregel
{
    public int LetzteMenge { get; private set; }

    public string Bezeichnung => "Attrappe";

    public decimal BerechneRabattsatz(int menge)
    {
        LetzteMenge = menge;
        return satz;
    }
}
