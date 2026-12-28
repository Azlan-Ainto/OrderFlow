using OrderFlow.Core;
using OrderFlow.Daten;

namespace OrderFlow.Tests;

public class KundenRepositoryImSpeicherTests : KundenRepositoryVertrag
{
    protected override IKundenRepository Erstelle() =>
        new KundenRepositoryImSpeicher();
}
