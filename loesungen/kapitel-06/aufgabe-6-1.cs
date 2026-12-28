// Aufgabe 6.1: Einkaufszettel ohne doppelte Einträge
List<string> einkaufszettel = [];

while (true)
{
    Console.Write("Was fehlt? (leer = fertig) ");
    string eintrag = (Console.ReadLine() ?? "").Trim();
    if (eintrag == "")
    {
        break;
    }

    if (einkaufszettel.Contains(eintrag))
    {
        Console.WriteLine("Steht schon drauf.");
    }
    else
    {
        einkaufszettel.Add(eintrag);
    }
}

einkaufszettel.Sort();
foreach (string eintrag in einkaufszettel)
{
    Console.WriteLine($"- {eintrag}");
}
