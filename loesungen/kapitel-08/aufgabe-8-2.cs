// Aufgabe 8.2: Auftragsbestätigung als Datei speichern
string ordner = Path.GetTempPath();

Console.WriteLine(SpeichereBestaetigung(
    Path.Combine(ordner, "auftrag-1001.txt")));
Console.WriteLine(SpeichereBestaetigung(
    Path.Combine(ordner, "gibt-es-nicht", "auftrag-1001.txt")));

static string SpeichereBestaetigung(string pfad)
{
    try
    {
        using StreamWriter datei = new(pfad);
        datei.WriteLine("Auftragsbestätigung 1001");
        datei.WriteLine("50 Stück LED-Lampe E27");
        return "gespeichert";
    }
    catch (Exception fehler)
        when (fehler is IOException or UnauthorizedAccessException)
    {
        // Voller Datenträger, fehlender Ordner, keine Rechte: Der
        // Auftrag selbst ist in Ordnung, nur die Datei fehlt.
        return $"nicht gespeichert ({fehler.GetType().Name})";
    }
}
