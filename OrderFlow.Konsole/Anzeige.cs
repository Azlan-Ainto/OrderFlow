namespace OrderFlow.Konsole;

static class Anzeige
{
    static readonly string[] Menuepunkte =
    [
        "Artikel erfassen",
        "Artikel anzeigen",
        "Preisstaffel anzeigen",
        "Lagerbewegung buchen"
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

    public static void ZeigeArtikel(
        string bezeichnung, decimal nettopreis, int bestand)
    {
        Console.WriteLine($"Artikel:     {bezeichnung}");
        Console.WriteLine($"Nettopreis:  {nettopreis:C}");
        Console.WriteLine($"Bestand:     {bestand} Stück");
        Console.WriteLine($"Status:      {Lager.ErmittleStatus(bestand)}");
    }

    public static void ZeigePreisstaffel(decimal nettopreis)
    {
        Console.WriteLine(" Menge  Rabatt   Bruttosumme");
        foreach (int menge in Staffelmengen)
        {
            decimal rabattsatz = Preisrechner.BerechneRabattsatz(menge);
            decimal bruttosumme =
                Preisrechner.BerechneBruttosumme(nettopreis, menge);

            Console.WriteLine(
                $"{menge,6}{rabattsatz,8:P0}{bruttosumme,14:C}");
        }
    }
}
