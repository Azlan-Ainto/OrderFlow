using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OrderFlow.Core;

namespace OrderFlow.Daten.Konfiguration;

class AuftragKonfiguration : IEntityTypeConfiguration<Auftrag>
{
    public void Configure(EntityTypeBuilder<Auftrag> tabelle)
    {
        tabelle.ToTable("Auftraege");
        tabelle.HasKey(auftrag => auftrag.Auftragsnummer);
        tabelle.Property(auftrag => auftrag.Auftragsnummer)
            .ValueGeneratedNever();
        tabelle.Property(auftrag => auftrag.Datum);

        // Ein Kunde hat viele Aufträge. Wer Aufträge hat, lässt sich
        // nicht löschen.
        tabelle.HasOne(auftrag => auftrag.Kunde)
            .WithMany()
            .HasForeignKey("Kundennummer")
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        // Positionen gehören zum Auftrag und verschwinden mit ihm.
        tabelle.HasMany(auftrag => auftrag.Positionen)
            .WithOne()
            .HasForeignKey("Auftragsnummer")
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);
    }
}
