namespace OrderFlow.Konsole;

static class Anzeige
{
    static readonly string[] Menuepunkte =
    [
        "Artikel erfassen",
        "Artikel anzeigen",
        "Preisstaffel anzeigen",
        "Lagerbewegung buchen",
        "Preis ändern",
        "Kunde erfassen",
        "Auftrag anlegen"
    ];

    static readonly int[] Staffelmengen = [1, 10, 50, 100];

    public static void ZeigeMenue()
    {
        Console.WriteLine();
        Console.WriteLine("=== OrderFlow ===");
        for (int i = 0; i < Menuepunkte.Length; i++)
        {
            Console.WriteLine($"[{i + 1}] {Menuepunkte[i]}");
        }
        Console.WriteLine("[0] Beenden");
        Console.Write("Auswahl: ");
    }

    public static void ZeigeArtikel(Artikel artikel)
    {
        Console.WriteLine($"Nummer:      {artikel.Artikelnummer}");
        Console.WriteLine($"Artikel:     {artikel.Bezeichnung}");
        Console.WriteLine($"Nettopreis:  {artikel.Nettopreis:C}");
        Console.WriteLine($"Bestand:     {artikel.Bestand} Stück");
        Console.WriteLine($"Status:      {artikel.Status}");
    }

    public static void ZeigeAuftrag(Auftrag auftrag)
    {
        Console.WriteLine($"Auftrag {auftrag.Auftragsnummer} " +
            $"vom {auftrag.Datum:dd.MM.yyyy}");
        Console.WriteLine(
            $"Kunde:   {auftrag.Kunde.Name}, {auftrag.Kunde.Ort}");
        Console.WriteLine(
            $"Artikel: {auftrag.Menge} x {auftrag.Artikel.Bezeichnung}");
        Console.WriteLine($"Netto:   {auftrag.Nettosumme,12:C}");
        Console.WriteLine($"Brutto:  {auftrag.Bruttosumme,12:C}");
    }

    public static void ZeigePreisstaffel(Artikel artikel)
    {
        Console.WriteLine(" Menge  Rabatt   Bruttosumme");
        foreach (int menge in Staffelmengen)
        {
            decimal rabattsatz = Preisrechner.BerechneRabattsatz(menge);
            decimal bruttosumme = Preisrechner.BerechneBruttosumme(
                artikel.Nettopreis, menge);

            Console.WriteLine(
                $"{menge,6}{rabattsatz,8:P0}{bruttosumme,14:C}");
        }
    }
}
