using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OrderFlow.Core;

namespace OrderFlow.Daten.Konfiguration;

class LagerartikelKonfiguration : IEntityTypeConfiguration<Lagerartikel>
{
    public void Configure(EntityTypeBuilder<Lagerartikel> tabelle)
    {
        // Geändert wird nur, wenn der Bestand noch derselbe ist wie
        // beim Laden. So überschreibt niemand die Buchung eines anderen.
        tabelle.Property(artikel => artikel.Bestand).IsConcurrencyToken();
    }
}
