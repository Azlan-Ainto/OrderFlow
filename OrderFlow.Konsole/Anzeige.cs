namespace OrderFlow.Konsole;

static class Anzeige
{
    static readonly string[] Menuepunkte =
    [
        "Artikel erfassen",
        "Artikelliste",
        "Preisstaffel anzeigen",
        "Lagerbewegung buchen",
        "Preis ändern",
        "Kunde erfassen",
        "Kundenliste",
        "Auftrag anlegen",
        "Auftragsliste"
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

    public static void ZeigeArtikelliste(
        IReadOnlyCollection<Artikel> alleArtikel)
    {
        Console.WriteLine("Nummer  Bezeichnung          Preis  Bestand");
        foreach (Artikel artikel in alleArtikel)
        {
            Console.WriteLine(
                $"{artikel.Artikelnummer,-8}{artikel.Bezeichnung,-17}" +
                $"{artikel.Nettopreis,9:C}{artikel.Bestand,9}  " +
                artikel.Status);
        }
        Console.WriteLine($"{alleArtikel.Count} Artikel");
    }

    public static void ZeigeKundenliste(
        IReadOnlyCollection<Kunde> alleKunden)
    {
        foreach (Kunde kunde in alleKunden)
        {
            Console.WriteLine(
                $"{kunde.Kundennummer}  {kunde.Name}, {kunde.Ort}");
        }
    }

    public static void ZeigeAuftrag(Auftrag auftrag)
    {
        Console.WriteLine($"Auftrag {auftrag.Auftragsnummer} " +
            $"vom {auftrag.Datum:dd.MM.yyyy}");
        Console.WriteLine($"{auftrag.Kunde.Name}, {auftrag.Kunde.Ort}");

        foreach (Auftragsposition position in auftrag.Positionen)
        {
            Console.WriteLine(
                $"{position.Menge,5} x {position.Artikel.Bezeichnung,-17}" +
                $"{position.Nettosumme,12:C}");
        }

        Console.WriteLine($"{"Netto",25}{auftrag.Nettosumme,12:C}");
        Console.WriteLine($"{"Brutto",25}{auftrag.Bruttosumme,12:C}");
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
