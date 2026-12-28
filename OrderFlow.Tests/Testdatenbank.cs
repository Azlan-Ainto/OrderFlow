using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using OrderFlow.Daten;

namespace OrderFlow.Tests;

// Eine echte SQLite-Datenbank, die nur im Arbeitsspeicher lebt. Sie
// verschwindet, sobald die Verbindung geschlossen wird.
sealed class Testdatenbank : IDisposable
{
    readonly SqliteConnection verbindung = new("Data Source=:memory:");

    public Testdatenbank()
    {
        verbindung.Open();
        using OrderFlowKontext kontext = NeuerKontext();
        kontext.Database.Migrate();
    }

    // Ein neuer Kontext hat nichts im Gedächtnis. Er wirkt deshalb wie
    // ein Neustart des Programms.
    public OrderFlowKontext NeuerKontext() =>
        new(new DbContextOptionsBuilder<OrderFlowKontext>()
            .UseSqlite(verbindung).Options);

    public void Dispose() => verbindung.Dispose();
}
