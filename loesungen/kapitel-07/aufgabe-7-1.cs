// Aufgabe 7.1: Aktionsrabatt für einen begrenzten Zeitraum
using System.Globalization;

CultureInfo.CurrentCulture = new CultureInfo("de-DE");

IRabattregel aktion = new Aktionsrabatt(
    new KeinRabatt(), 0.15m, letzterTag: new DateOnly(2027, 1, 31));

Zeige(aktion, new DateOnly(2027, 1, 31));
Zeige(aktion, new DateOnly(2027, 2, 1));

static void Zeige(IRabattregel regel, DateOnly tag) =>
    Console.WriteLine($"{tag}: {regel.BerechneRabattsatz(1, tag):P0}");

interface IRabattregel
{
    decimal BerechneRabattsatz(int menge, DateOnly tag);
}

class KeinRabatt : IRabattregel
{
    public decimal BerechneRabattsatz(int menge, DateOnly tag) => 0m;
}

class Aktionsrabatt : IRabattregel
{
    readonly IRabattregel grundregel;
    readonly decimal aktionssatz;
    readonly DateOnly letzterTag;

    public Aktionsrabatt(
        IRabattregel grundregel, decimal aktionssatz, DateOnly letzterTag)
    {
        this.grundregel = grundregel;
        this.aktionssatz = aktionssatz;
        this.letzterTag = letzterTag;
    }

    // Der Tag kommt von außen. Riefe die Regel selbst DateTime.Now auf,
    // ließe sich das Ende der Aktion heute nicht ausprobieren.
    public decimal BerechneRabattsatz(int menge, DateOnly tag)
    {
        decimal normal = grundregel.BerechneRabattsatz(menge, tag);
        return tag <= letzterTag ? Math.Max(normal, aktionssatz) : normal;
    }
}
