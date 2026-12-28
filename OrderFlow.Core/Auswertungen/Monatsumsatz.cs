namespace OrderFlow.Core;

// Der Monat ist immer der Erste, zum Beispiel der 01.12.2026.
public record Monatsumsatz(
    DateOnly Monat, int AnzahlAuftraege, decimal Nettosumme);
