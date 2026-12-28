namespace OrderFlow.Konsole;

// Der Monat ist immer der Erste, zum Beispiel der 01.12.2026.
record Monatsumsatz(
    DateOnly Monat, int AnzahlAuftraege, decimal Nettosumme);
