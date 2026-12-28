// OrderFlow – Kapitel 2: Daten & Logik
using System.Globalization;
using System.Text;

// Ohne UTF-8 zeigt die Konsole statt des Eurozeichens ein ?.
Console.OutputEncoding = Encoding.UTF8;

// Fest auf Deutsch, damit das Komma auf jedem Rechner
// als Dezimaltrennzeichen gilt.
CultureInfo.CurrentCulture = new CultureInfo("de-DE");

// Der Steuersatz steht nur hier. Ändert er sich, ist es eine Stelle.
const decimal Mehrwertsteuersatz = 0.19m;

Console.WriteLine("=== OrderFlow: Artikel erfassen ===");

// --- Eingabe ---
Console.Write("Bezeichnung: ");
string bezeichnung = Console.ReadLine() ?? "";

Console.Write("Nettopreis in Euro: ");
decimal nettopreis = decimal.Parse(Console.ReadLine() ?? "");

Console.Write("Menge: ");
int menge = int.Parse(Console.ReadLine() ?? "");

// --- Verarbeitung ---
decimal nettosumme = nettopreis * menge;

// Gerundet wird einmal für die ganze Position. Würden wir je Stück
// runden, wüchse der Rundungsfehler mit der Menge.
decimal steuerbetrag = Math.Round(
    nettosumme * Mehrwertsteuersatz,
    2,
    MidpointRounding.AwayFromZero);

decimal bruttosumme = nettosumme + steuerbetrag;

// --- Ausgabe ---
Console.WriteLine();
Console.WriteLine($"Artikel:      {bezeichnung}");
Console.WriteLine($"Menge:        {menge,12:N0} Stück");
Console.WriteLine($"Einzelpreis:  {nettopreis,12:C}");
Console.WriteLine($"Nettosumme:   {nettosumme,12:C}");
Console.WriteLine($"MwSt. {Mehrwertsteuersatz:P0}:   {steuerbetrag,12:C}");
Console.WriteLine($"Bruttosumme:  {bruttosumme,12:C}");
