namespace OrderFlow.Konsole;

// Rechnet nur. Keine Methode liest von der Tastatur oder schreibt auf
// den Bildschirm. Deshalb lässt sich jede einzeln prüfen und später
// unverändert in anderen Programmen verwenden.
static class Preisrechner
{
    const decimal Mehrwertsteuersatz = 0.19m;

    public static decimal BerechneRabattsatz(int menge)
    {
        int rabattProzent = menge switch
        {
            >= 100 => 10,
            >= 50 => 5,
            >= 10 => 2,
            _ => 0
        };

        return rabattProzent / 100;
    }

    public static decimal BerechneNettosumme(
        decimal nettopreis, int menge)
    {
        decimal rabattsatz = BerechneRabattsatz(menge);
        return Runde(nettopreis * menge * (1 - rabattsatz));
    }

    public static decimal BerechneSteuer(decimal nettosumme)
    {
        return Runde(nettosumme * Mehrwertsteuersatz);
    }

    public static decimal BerechneBruttosumme(
        decimal nettopreis, int menge)
    {
        decimal nettosumme = BerechneNettosumme(nettopreis, menge);
        return nettosumme + BerechneSteuer(nettosumme);
    }

    // Die Rundungsregel steht nur hier. Math.Round würde ohne den
    // dritten Wert halbe Cent zur geraden Ziffer runden.
    static decimal Runde(decimal betrag) =>
        Math.Round(betrag, 2, MidpointRounding.AwayFromZero);
}
