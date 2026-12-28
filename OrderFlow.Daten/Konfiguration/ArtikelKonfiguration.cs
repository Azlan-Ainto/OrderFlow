using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OrderFlow.Core;

namespace OrderFlow.Daten.Konfiguration;

class ArtikelKonfiguration : IEntityTypeConfiguration<Artikel>
{
    public void Configure(EntityTypeBuilder<Artikel> tabelle)
    {
        tabelle.ToTable("Artikel", t => t.HasCheckConstraint(
            "CK_Artikel_Bestand", "\"Bestand\" >= 0"));

        // NOCASE: "a-1001" findet auch in der Datenbank "A-1001".
        tabelle.HasKey(artikel => artikel.Artikelnummer);
        tabelle.Property(artikel => artikel.Artikelnummer)
            .UseCollation("NOCASE");

        tabelle.Property(artikel => artikel.Bezeichnung);
        tabelle.Property(artikel => artikel.Nettopreis)
            .HasColumnName("NettopreisCent")
            .HasConversion(Umrechnung.InCent);

        // Eine Tabelle für beide Arten. Die Spalte Art sagt, welche
        // Klasse beim Laden entstehen soll.
        tabelle.HasDiscriminator<string>("Art")
            .HasValue<Lagerartikel>("Lager")
            .HasValue<Dienstleistung>("Dienst");
    }
}
