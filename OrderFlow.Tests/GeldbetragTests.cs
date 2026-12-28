using OrderFlow.Core;

namespace OrderFlow.Tests;

public class GeldbetragTests
{
    [Theory]
    [InlineData("4,99", true)]
    [InlineData("5", true)]
    [InlineData("4,999", false)]
    [InlineData("4.99", false)]
    [InlineData("vier", false)]
    public void Betraege_bestehen_aus_ganzen_Cent(
        string text, bool erwartet)
    {
        Assert.Equal(
            erwartet, Geldbetrag.VersucheZuLesen(text, out _));
    }
}
