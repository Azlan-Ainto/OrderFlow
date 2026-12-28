// Aufgabe 9.3: Wer hat lange nichts bestellt?
DateOnly heute = new(2027, 1, 15);
string[] kunden = ["Berg", "Yilmaz", "Lindner", "Rosenow"];
Bestellung[] bestellungen =
[
    new("Berg", new(2026, 12, 17)),
    new("Yilmaz", new(2026, 8, 3)),
    new("Lindner", new(2026, 6, 20)),
    new("Lindner", new(2026, 12, 10))
];

// Any() liefert auch dann false, wenn es gar keine Bestellung gibt.
// Deshalb sind Kunden ohne jede Bestellung automatisch dabei.
DateOnly grenze = heute.AddDays(-90);
IEnumerable<string> ruhende = kunden.Where(kunde =>
    !bestellungen.Any(b => b.Kunde == kunde && b.Datum >= grenze));

Console.WriteLine(string.Join(", ", ruhende));

record Bestellung(string Kunde, DateOnly Datum);
