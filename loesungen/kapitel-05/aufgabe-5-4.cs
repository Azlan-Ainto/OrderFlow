// Aufgabe 5.4: Aufträge bezahlen
Auftrag auftrag = new Auftrag(1001);

Console.WriteLine(auftrag.IstBezahlt);
Console.WriteLine(auftrag.VersucheZahlung(new DateOnly(2027, 1, 20)));
Console.WriteLine(auftrag.VersucheZahlung(new DateOnly(2027, 2, 1)));
Console.WriteLine($"{auftrag.BezahltAm:dd.MM.yyyy}");

class Auftrag
{
    public int Auftragsnummer { get; }
    public DateOnly? BezahltAm { get; private set; }

    // Kein eigenes bool: Zwei Angaben zum selben Sachverhalt könnten
    // sich irgendwann widersprechen.
    public bool IstBezahlt => BezahltAm is not null;

    public Auftrag(int auftragsnummer) => Auftragsnummer = auftragsnummer;

    public bool VersucheZahlung(DateOnly datum)
    {
        if (IstBezahlt)
        {
            return false;
        }

        BezahltAm = datum;
        return true;
    }
}
