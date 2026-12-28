// Aufgabe 6.2: Verkaufte Stückzahlen je Artikel
string[] verkaeufe =
    ["Lampe", "Kabel", "Lampe", "Dose", "Lampe", "Kabel"];

Dictionary<string, int> anzahlNachArtikel = [];

foreach (string artikel in verkaeufe)
{
    // Beim ersten Mal gibt es den Schlüssel noch nicht. Dann liefert
    // GetValueOrDefault die 0, mit der wir weiterzählen.
    anzahlNachArtikel[artikel] =
        anzahlNachArtikel.GetValueOrDefault(artikel) + 1;
}

foreach ((string artikel, int anzahl) in anzahlNachArtikel)
{
    Console.WriteLine($"{artikel}: {anzahl}");
}
