namespace OrderFlow.Core;

// Rechnet nur. Keine Methode liest von der Tastatur oder schreibt auf
// den Bildschirm. Deshalb lässt sich jede einzeln prüfen und später
// unverändert in anderen Programmen verwenden.
public static class Preisrechner
{
    const decimal Mehrwertsteuersatz = 0.19m;

    public static decimal BerechneNettosumme(
        decimal nettopreis, int menge, decimal rabattsatz)
    {
        return Runde(nettopreis * menge * (1 - rabattsatz));
    }

    public static decimal BerechneSteuer(decimal nettosumme)
    {
        return Runde(nettosumme * Mehrwertsteuersatz);
    }

    public static decimal BerechneBruttosumme(
        decimal nettopreis, int menge, decimal rabattsatz)
    {
        decimal nettosumme =
            BerechneNettosumme(nettopreis, menge, rabattsatz);
        return nettosumme + BerechneSteuer(nettosumme);
    }

    // Die Rundungsregel steht nur hier. Math.Round würde ohne den
    // dritten Wert halbe Cent zur geraden Ziffer runden.
    static decimal Runde(decimal betrag) =>
        Math.Round(betrag, 2, MidpointRounding.AwayFromZero);
}
