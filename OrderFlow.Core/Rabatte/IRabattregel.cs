namespace OrderFlow.Core;

public interface IRabattregel
{
    string Bezeichnung { get; }

    decimal BerechneRabattsatz(int menge);
}
