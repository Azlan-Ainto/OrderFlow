// Aufgabe 6.4: Die letzten Einträge einer beliebigen Liste
List<int> auftragsnummern = [1001, 1002, 1003, 1004];
List<string> orte = ["Hagen", "Dortmund"];

Console.WriteLine(string.Join(", ", LetzteEintraege(auftragsnummern, 3)));
Console.WriteLine(string.Join(", ", LetzteEintraege(orte, 3)));

static List<T> LetzteEintraege<T>(List<T> liste, int anzahl)
{
    // Enthält die Liste weniger Einträge, beginnen wir einfach vorn.
    int start = Math.Max(0, liste.Count - anzahl);
    return liste.GetRange(start, liste.Count - start);
}
