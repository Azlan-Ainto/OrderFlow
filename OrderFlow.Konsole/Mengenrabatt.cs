namespace OrderFlow.Konsole;

class Mengenrabatt : IRabattregel
{
    // Die größte Menge zuerst: Die erste passende Stufe gewinnt.
    static readonly Rabattstufe[] Stufen =
    [
        new(100, 0.10m),
        new(50, 0.05m),
        new(10, 0.02m)
    ];

    public string Bezeichnung => "Mengenrabatt";

    public decimal BerechneRabattsatz(int menge)
    {
        foreach (Rabattstufe stufe in Stufen)
        {
            if (menge >= stufe.AbMenge)
            {
                return stufe.Satz;
            }
        }

        return 0m;
    }
}
