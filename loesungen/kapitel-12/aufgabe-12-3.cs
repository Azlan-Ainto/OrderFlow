#:package xunit.v3@4.0.4

// Aufgabe 12.3: Zuerst der Test
// Reihenfolge beim Schreiben: 1. die Tests, 2. eine Methode, die immer
// 0 liefert (rot), 3. die richtige Bedingung (grün), 4. die Zahlen als
// Konstanten (aufräumen, immer noch grün).
// Schon mit der 0 waren die Fälle 50 und 500 grün. Deshalb braucht es
// immer auch Fälle, die etwas anderes als den Standardwert erwarten.
using Xunit;

public class MindermengenzuschlagTests
{
    [Theory]
    [InlineData(0.01, 5)]
    [InlineData(49.99, 5)]
    [InlineData(50, 0)]
    [InlineData(500, 0)]
    public void Unter_fuenfzig_Euro_kostet_es_fuenf_Euro_extra(
        decimal nettosumme, decimal erwartet)
    {
        Assert.Equal(erwartet, Mindermenge.BerechneZuschlag(nettosumme));
    }
}

static class Mindermenge
{
    const decimal Grenze = 50m;
    const decimal Zuschlag = 5m;

    public static decimal BerechneZuschlag(decimal nettosumme) =>
        nettosumme < Grenze ? Zuschlag : 0m;
}
