// Aufgabe 7.5: Auftragsstatus
Auftrag auftrag = new();

Console.WriteLine(auftrag.VerbucheZahlung());
Console.WriteLine(auftrag.Liefere());
Console.WriteLine(auftrag.Liefere());
Console.WriteLine(auftrag.VerbucheZahlung());
Console.WriteLine(auftrag.Status);

enum Auftragsstatus
{
    Offen,
    Geliefert,
    Bezahlt
}

class Auftrag
{
    public Auftragsstatus Status { get; private set; } =
        Auftragsstatus.Offen;

    public bool Liefere() =>
        Wechsle(Auftragsstatus.Offen, Auftragsstatus.Geliefert);

    public bool VerbucheZahlung() =>
        Wechsle(Auftragsstatus.Geliefert, Auftragsstatus.Bezahlt);

    // Alle erlaubten Übergänge laufen hier durch. So lässt sich keiner
    // überspringen oder doppelt ausführen.
    bool Wechsle(Auftragsstatus von, Auftragsstatus nach)
    {
        if (Status != von)
        {
            return false;
        }

        Status = nach;
        return true;
    }
}
