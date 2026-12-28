// OrderFlow – Kapitel 7: OOP für Fortgeschrittene
using System.Globalization;
using System.Text;
using OrderFlow.Konsole;

Console.OutputEncoding = Encoding.UTF8;
CultureInfo.CurrentCulture = new CultureInfo("de-DE");

Lager lager = new();
Kundenkartei kunden = new();
List<Auftrag> auftraege = [];

Beispieldaten.Fuelle(lager, kunden);

Hauptmenue hauptmenue = new(lager, kunden, auftraege);
hauptmenue.Starte();

Console.WriteLine("Bis zum nächsten Mal!");
