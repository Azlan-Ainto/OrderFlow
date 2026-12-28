using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OrderFlow.Core;

namespace OrderFlow.Daten.Konfiguration;

class AuftragspositionKonfiguration
    : IEntityTypeConfiguration<Auftragsposition>
{
    public void Configure(EntityTypeBuilder<Auftragsposition> tabelle)
    {
        tabelle.ToTable("Auftragspositionen");

        // Die Id gibt es nur in der Tabelle. Die Klasse braucht sie nicht.
        tabelle.Property<int>("Id");
        tabelle.HasKey("Id");

        tabelle.HasOne(position => position.Artikel)
            .WithMany()
            .HasForeignKey("Artikelnummer")
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        tabelle.Property(position => position.Menge);
        tabelle.Property(position => position.Einzelpreis)
            .HasColumnName("EinzelpreisCent")
            .HasConversion(Umrechnung.InCent);
        tabelle.Property(position => position.Rabattsatz)
            .HasColumnName("RabattProzent")
            .HasColumnType("NUMERIC")
            .HasConversion(Umrechnung.InProzent);
    }
}
