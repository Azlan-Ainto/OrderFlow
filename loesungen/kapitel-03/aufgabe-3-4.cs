// Aufgabe 3.4: Regalplan mit Trennlinie nach je fünf Fächern
const int AnzahlFaecher = 12;

for (int fach = 1; fach <= AnzahlFaecher; fach++)
{
    Console.WriteLine($"Fach {fach:00}");

    bool blockIstVoll = fach % 5 == 0;
    bool weitereFaecherFolgen = fach < AnzahlFaecher;
    if (blockIstVoll && weitereFaecherFolgen)
    {
        Console.WriteLine("-------");
    }
}
