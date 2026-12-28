using Microsoft.EntityFrameworkCore;
using OrderFlow.Core;

namespace OrderFlow.Daten;

// Die Verbindung zwischen Klassen und Tabellen.
public class OrderFlowKontext(DbContextOptions<OrderFlowKontext> optionen)
    : DbContext(optionen)
{
    public DbSet<Artikel> Artikel => Set<Artikel>();
    public DbSet<Kunde> Kunden => Set<Kunde>();
    public DbSet<Auftrag> Auftraege => Set<Auftrag>();

    // Sammelt alle Klassen aus dem Ordner Konfiguration ein.
    protected override void OnModelCreating(ModelBuilder modell) =>
        modell.ApplyConfigurationsFromAssembly(
            typeof(OrderFlowKontext).Assembly);

    // Schreibt alles, was sich seit dem Laden geändert hat, in einer
    // einzigen Transaktion.
    public async Task SichereAsync()
    {
        try
        {
            await SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            throw new GeschaeftsregelException(
                "Die Daten wurden inzwischen an einem anderen Platz " +
                "geändert. Bitte noch einmal versuchen.");
        }
    }
}
