using OrderFlow.Core;

namespace OrderFlow.Tests;

public class ArchitekturTests
{
    // Alle Bausteine, die OrderFlow.Core.dll tatsächlich benutzt.
    readonly List<string> verweise = typeof(Artikel).Assembly
        .GetReferencedAssemblies()
        .Select(verweis => verweis.Name!)
        .ToList();

    [Fact]
    public void Der_Kern_kennt_keine_Konsole()
    {
        Assert.DoesNotContain("System.Console", verweise);
    }

    [Fact]
    public void Der_Kern_kennt_kein_anderes_OrderFlow_Projekt()
    {
        Assert.DoesNotContain(
            verweise, name => name.StartsWith("OrderFlow"));
    }
}
