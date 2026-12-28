// Aufgabe 3.2: Drei Versuche für die PIN
const string RichtigePin = "4711";
const int MaximaleVersuche = 3;

bool angemeldet = false;

for (int versuch = 1; versuch <= MaximaleVersuche; versuch++)
{
    Console.Write($"PIN (Versuch {versuch} von {MaximaleVersuche}): ");
    if (Console.ReadLine() == RichtigePin)
    {
        angemeldet = true;
        break;
    }
}

Console.WriteLine(angemeldet ? "Willkommen!" : "Zugang gesperrt.");
