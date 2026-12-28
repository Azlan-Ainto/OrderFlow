// Aufgabe 5.2: Ein Kunde zieht um
Kunde kunde = new Kunde("Hausverwaltung Berg", "Hagen");
kunde.ZieheUm("Dortmund");
Console.WriteLine($"{kunde.Name}, {kunde.Ort}");

class Kunde
{
    public string Name { get; }
    public string Ort { get; private set; }

    public Kunde(string name, string ort)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        Name = name;
        Ort = PruefeOrt(ort);
    }

    public void ZieheUm(string neuerOrt) => Ort = PruefeOrt(neuerOrt);

    // Dieselbe Regel für Konstruktor und Umzug, aber nur einmal im Code.
    static string PruefeOrt(string ort)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(ort);
        return ort.Trim();
    }
}
