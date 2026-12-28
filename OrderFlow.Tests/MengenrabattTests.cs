using OrderFlow.Core;

namespace OrderFlow.Tests;

public class MengenrabattTests
{
    [Theory]
    [InlineData(1, 0)]
    [InlineData(9, 0)]
    [InlineData(10, 0.02)]
    [InlineData(49, 0.02)]
    [InlineData(50, 0.05)]
    [InlineData(99, 0.05)]
    [InlineData(100, 0.10)]
    [InlineData(5000, 0.10)]
    public void Jede_Stufe_beginnt_bei_der_richtigen_Menge(
        int menge, decimal erwartet)
    {
        Mengenrabatt regel = new();

        Assert.Equal(erwartet, regel.BerechneRabattsatz(menge));
    }
}
