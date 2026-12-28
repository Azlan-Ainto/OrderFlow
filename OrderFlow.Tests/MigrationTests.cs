using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using OrderFlow.Core;
using OrderFlow.Daten;

namespace OrderFlow.Tests;

public class MigrationTests
{
    // Rot, wenn jemand eine Klasse ändert und die Migration vergisst.
    [Fact]
    public void Modell_und_Migrationen_passen_zusammen()
    {
        using OrderFlowKontext kontext = NeuerKontext(new());

        Assert.False(kontext.Database.HasPendingModelChanges());
    }

    [Fact]
    public void Alte_Artikel_bekommen_den_ueblichen_Mindestbestand()
    {
        using SqliteConnection verbindung = new("Data Source=:memory:");
        verbindung.Open();
        using OrderFlowKontext kontext = NeuerKontext(verbindung);
        IMigrator umzug = kontext.GetService<IMigrator>();

        // Eine Datenbank von gestern mit einem Artikel darin
        umzug.Migrate("ErsteTabellen");
        kontext.Database.ExecuteSqlRaw("""
            INSERT INTO Artikel
                (Artikelnummer, Art, Bezeichnung, NettopreisCent, Bestand)
            VALUES ('A-1', 'Lager', 'Kabel', 3990, 5)
            """);

        umzug.Migrate();

        Lagerartikel artikel =
            kontext.Artikel.OfType<Lagerartikel>().Single();
        Assert.Equal(10, artikel.Mindestbestand);
        Assert.True(artikel.IstKnapp);
    }

    static OrderFlowKontext NeuerKontext(SqliteConnection verbindung) =>
        new(new DbContextOptionsBuilder<OrderFlowKontext>()
            .UseSqlite(verbindung).Options);
}
