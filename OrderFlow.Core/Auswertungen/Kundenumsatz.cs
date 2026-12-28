namespace OrderFlow.Core;

public record Kundenumsatz(
    Kunde Kunde, int AnzahlAuftraege, decimal Nettosumme);
