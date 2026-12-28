using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OrderFlow.Core;

namespace OrderFlow.Daten.Konfiguration;

class KundeKonfiguration : IEntityTypeConfiguration<Kunde>
{
    public void Configure(EntityTypeBuilder<Kunde> tabelle)
    {
        tabelle.ToTable("Kunden");
        tabelle.HasKey(kunde => kunde.Kundennummer);
        tabelle.Property(kunde => kunde.Kundennummer).ValueGeneratedNever();
        tabelle.Property(kunde => kunde.Name);

        // Die Adresse ist kein eigenes Ding, sondern ein Teil des
        // Kunden. Ihre drei Werte stehen in seiner Zeile.
        tabelle.ComplexProperty(kunde => kunde.Adresse, adresse =>
        {
            adresse.Property(a => a.Strasse).HasColumnName("Strasse");
            adresse.Property(a => a.Postleitzahl)
                .HasColumnName("Postleitzahl");
            adresse.Property(a => a.Ort).HasColumnName("Ort");
        });
    }
}
