namespace OrderFlow.Konsole;

interface IRabattregel
{
    string Bezeichnung { get; }

    decimal BerechneRabattsatz(int menge);
}
