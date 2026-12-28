// Aufgabe 10.1: Rechnen und Ausgeben trennen
// Der untere Teil könnte jetzt nach OrderFlow.Core umziehen.
decimal warenwert = 180m;
decimal kosten = Versand.BerechneKosten(warenwert);
decimal bisFrei = Versand.BerechneBetragBisVersandfrei(warenwert);

Console.WriteLine($"Versand: {kosten:C}");
if (bisFrei > 0)
{
    Console.WriteLine($"Noch {bisFrei:C} bis zum freien Versand.");
}

static class Versand
{
    const decimal FreiAb = 200m;
    const decimal Pauschale = 6.90m;

    public static decimal BerechneKosten(decimal warenwert) =>
        warenwert >= FreiAb ? 0m : Pauschale;

    // Liefert die Zahl. Wie der Hinweis lautet und ob er überhaupt
    // erscheint, entscheidet die Oberfläche.
    public static decimal BerechneBetragBisVersandfrei(
        decimal warenwert) =>
        Math.Max(0m, FreiAb - warenwert);
}
