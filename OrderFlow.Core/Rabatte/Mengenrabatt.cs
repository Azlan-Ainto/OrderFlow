namespace OrderFlow.Core;

public class Mengenrabatt : IRabattregel
{
    // Die größte Menge zuerst: Die erste passende Stufe gewinnt.
    static readonly Rabattstufe[] Stufen =
    [
        new(100, 0.10m),
        new(50, 0.05m),
        new(10, 0.02m)
    ];

    public string Bezeichnung => "Mengenrabatt";

    public decimal BerechneRabattsatz(int menge) =>
        Stufen.FirstOrDefault(stufe => menge >= stufe.AbMenge)?.Satz ?? 0m;
}
