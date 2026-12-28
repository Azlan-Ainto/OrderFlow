using Microsoft.EntityFrameworkCore;
using OrderFlow.Core;
using OrderFlow.Daten;

namespace OrderFlow.App;

// Nur für die Vorschau: Ohne Artikel gäbe es nichts zu sehen.
static class Vorfuehrdaten
{
    public static void LegeAnWennLeer(IServiceProvider dienste)
    {
        using IServiceScope start = dienste.CreateScope();
        OrderFlowKontext kontext =
            start.ServiceProvider.GetRequiredService<OrderFlowKontext>();
        kontext.Database.Migrate();
        if (kontext.Artikel.Any())
        {
            return;
        }

        kontext.Artikel.AddRange(
            new Lagerartikel("A-1001", "LED-Lampe E27", 4.99m, 30),
            new Lagerartikel("A-1003", "Kabel NYM-J 50 m", 39.90m, 5),
            new Lagerartikel("A-1006", "Bewegungsmelder", 24.50m, 0),
            new Dienstleistung("D-2001", "Montagestunde", 58.50m));
        kontext.SaveChanges();
    }
}
