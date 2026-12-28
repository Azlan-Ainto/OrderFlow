// Aufgabe 15.1: Vorhersage
//
// Ausgabe: A, C, B, D
// Bis zum ersten await läuft KocheAsync wie eine gewöhnliche Methode,
// also kommt A sofort. Beim await geht es beim Aufrufer weiter: C. Erst
// danach ist die Wartezeit um: B. D wartet auf das Ergebnis.
//
// Mit "await KocheAsync()" in der ersten Zeile hieße es A, B, C, D.
Task kochen = KocheAsync();
Console.WriteLine("C");
await kochen;
Console.WriteLine("D");

async Task KocheAsync()
{
    Console.WriteLine("A");
    await Task.Delay(200);
    Console.WriteLine("B");
}
