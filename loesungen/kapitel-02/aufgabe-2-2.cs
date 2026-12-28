// Aufgabe 2.2: Kartons packen
const int StueckProKarton = 24;

Console.Write("Bestellte Menge: ");
int menge = int.Parse(Console.ReadLine() ?? "");

int volleKartons = menge / StueckProKarton;
int restmenge = menge % StueckProKarton;

Console.WriteLine($"Volle Kartons: {volleKartons}");
Console.WriteLine($"Einzeln:       {restmenge}");
