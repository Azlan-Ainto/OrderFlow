namespace OrderFlow.Core;

public class Stammkundenrabatt : IRabattregel
{
    const decimal Treuebonus = 0.03m;

    // Baut auf einer anderen Regel auf, statt sie zu kopieren.
    readonly IRabattregel grundregel;

    public string Bezeichnung =>
        $"{grundregel.Bezeichnung} + {Treuebonus:P0} Treuebonus";

    public Stammkundenrabatt(IRabattregel grundregel) =>
        this.grundregel = grundregel;

    public decimal BerechneRabattsatz(int menge) =>
        grundregel.BerechneRabattsatz(menge) + Treuebonus;
}
