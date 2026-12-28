// Aufgabe 16.4: Echt oder erfunden?
//
// Echt sind:
//   Enumerable.Chunk          teilt eine Liste in Stapel
//   string.IsNullOrWhiteSpace prüft auf null, leer und nur Leerzeichen
//   DateOnly.FromDateTime     schneidet die Uhrzeit ab
//
// Erfunden sind:
//   DateOnly.Today            So etwas hat nur DateTime.
//   List<T>.AddSorted         Listen sortierst du mit Sort oder OrderBy.
//   Math.RoundMoney           Es gibt Math.Round mit MidpointRounding.
//
// Der Compiler verrät es sofort: CS0117 heißt "Der Typ enthält keine
// Definition dafür", CS1061 dasselbe für ein Objekt.
foreach (int[] stapel in Enumerable.Range(1, 7).Chunk(3))
{
    Console.WriteLine(string.Join(", ", stapel));
}

Console.WriteLine(string.IsNullOrWhiteSpace("   "));
Console.WriteLine(DateOnly.FromDateTime(new(2027, 1, 15, 8, 30, 0)));
