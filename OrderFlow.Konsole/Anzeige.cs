using OrderFlow.Core;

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
        "Auftragsliste",
        "Auswertungen",
        "Mindestbestand festlegen",
        "Auftrag stornieren",
        "Kunde suchen"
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
        Console.WriteLine("Nummer  Bezeichnung          Preis  Verfügbar");
        foreach (Artikel artikel in alleArtikel)
        {
            Console.WriteLine(
                $"{artikel.Artikelnummer,-8}{artikel.Bezeichnung,-17}" +
                $"{artikel.Nettopreis,9:C}  {artikel.Verfuegbarkeit}");
        }
        Console.WriteLine($"{alleArtikel.Count} Artikel");
    }

    public static void ZeigeKundenliste(
        IReadOnlyCollection<Kunde> alleKunden)
    {
        foreach (Kunde kunde in alleKunden)
        {
            Console.WriteLine(kunde);
            Console.WriteLine($"      {kunde.Adresse}");
            Console.WriteLine($"      {kunde.Rabattregel.Bezeichnung}");
        }
    }

    public static void ZeigeAuftrag(Auftrag auftrag)
    {
        Console.WriteLine($"Auftrag {auftrag.Auftragsnummer} " +
            $"vom {auftrag.Datum:dd.MM.yyyy}");
        if (auftrag.IstStorniert)
        {
            Console.WriteLine(
                $"*** STORNIERT am {auftrag.StorniertAm:dd.MM.yyyy} ***");
        }

        Console.WriteLine(auftrag.Kunde.Name);
        Console.WriteLine(auftrag.Kunde.Adresse);

        foreach (Auftragsposition position in auftrag.Positionen)
        {
            Artikel artikel = position.Artikel;
            Console.WriteLine(
                $"{position.Menge,5} {artikel.Einheit,-6}" +
                $"{artikel.Bezeichnung,-17}" +
                $"{position.Rabattsatz,5:P0}{position.Nettosumme,12:C}");
        }

        Console.WriteLine($"{"Netto",28}{auftrag.Nettosumme,18:C}");
        Console.WriteLine($"{"Brutto",28}{auftrag.Bruttosumme,18:C}");
    }

    public static void ZeigeMonatsumsaetze(
        IReadOnlyCollection<Monatsumsatz> umsaetze)
    {
        Console.WriteLine("Monat          Aufträge          Netto");
        foreach (Monatsumsatz umsatz in umsaetze)
        {
            Console.WriteLine($"{umsatz.Monat,-15:MMMM yyyy}" +
                $"{umsatz.AnzahlAuftraege,8}{umsatz.Nettosumme,15:C}");
        }
        Console.WriteLine($"{"Summe",-15}" +
            $"{umsaetze.Sum(umsatz => umsatz.AnzahlAuftraege),8}" +
            $"{umsaetze.Sum(umsatz => umsatz.Nettosumme),15:C}");
    }

    public static void ZeigeTopKunden(
        IReadOnlyCollection<Kundenumsatz> umsaetze)
    {
        Console.WriteLine();
        Console.WriteLine("Top-Kunden");
        foreach ((int index, Kundenumsatz umsatz) in umsaetze.Index())
        {
            Console.WriteLine($"{index + 1}. {umsatz.Kunde.Name,-23}" +
                $"{umsatz.Nettosumme,12:C}");
        }
    }

    public static void ZeigeArtikelabsatz(
        IReadOnlyCollection<Artikelabsatz> absatz)
    {
        Console.WriteLine();
        Console.WriteLine("Verkaufte Artikel");
        foreach (Artikelabsatz zeile in absatz)
        {
            Console.WriteLine($"{zeile.Artikel.Bezeichnung,-16}" +
                $"{zeile.Menge,4} {zeile.Artikel.Einheit,-5}" +
                $"{zeile.Nettosumme,12:C}");
        }
    }

    public static void ZeigeKritischeBestaende(
        IReadOnlyCollection<Lagerartikel> artikel)
    {
        Console.WriteLine();
        Console.WriteLine("Nachbestellen");
        foreach (Lagerartikel eintrag in artikel)
        {
            Console.WriteLine($"{eintrag.Bezeichnung,-16}" +
                $"{eintrag.Bestand,4} {eintrag.Einheit}");
        }
    }

    public static void ZeigePreisstaffel(
        Artikel artikel, IRabattregel rabattregel)
    {
        Console.WriteLine($"{artikel}, {rabattregel.Bezeichnung}");
        Console.WriteLine(" Menge  Rabatt   Bruttosumme");
        foreach (int menge in Staffelmengen)
        {
            decimal rabattsatz =
                artikel.ErmittleRabattsatz(menge, rabattregel);
            decimal bruttosumme = Preisrechner.BerechneBruttosumme(
                artikel.Nettopreis, menge, rabattsatz);

            Console.WriteLine(
                $"{menge,6}{rabattsatz,8:P0}{bruttosumme,14:C}");
        }
    }
}
