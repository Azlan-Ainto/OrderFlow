// Aufgabe 2.1: Handwerkerrechnung
using System.Globalization;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;
CultureInfo.CurrentCulture = new CultureInfo("de-DE");

const decimal Mehrwertsteuersatz = 0.19m;
const decimal Stundensatz = 58.50m;

Console.Write("Arbeitsstunden: ");
decimal arbeitsstunden = decimal.Parse(Console.ReadLine() ?? "");

Console.Write("Materialkosten netto: ");
decimal materialkosten = decimal.Parse(Console.ReadLine() ?? "");

decimal arbeitslohn = arbeitsstunden * Stundensatz;
decimal nettosumme = arbeitslohn + materialkosten;
decimal steuerbetrag = Math.Round(
    nettosumme * Mehrwertsteuersatz, 2, MidpointRounding.AwayFromZero);

Console.WriteLine($"Arbeitslohn:  {arbeitslohn,10:C}");
Console.WriteLine($"Material:     {materialkosten,10:C}");
Console.WriteLine($"MwSt.:        {steuerbetrag,10:C}");
Console.WriteLine($"Endbetrag:    {nettosumme + steuerbetrag,10:C}");
