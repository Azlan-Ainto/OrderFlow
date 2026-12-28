// Aufgabe 9.2: Vorhersage
//
// Die Abfrage läuft zweimal, jedes Mal mit den aktuellen Daten:
// Count() sieht drei passende Zahlen (12, 30, 25). Danach kommt die 40
// dazu, also sind es bei Sum() vier: 12 + 30 + 25 + 40 = 107.
// Mit ToList() am Ende der Abfrage wären es 3 und 67.
List<int> mengen = [5, 12, 30, 8, 25];
IEnumerable<int> grosse = mengen.Where(menge => menge > 10);

Console.WriteLine(grosse.Count());
mengen.Add(40);
Console.WriteLine(grosse.Sum());
