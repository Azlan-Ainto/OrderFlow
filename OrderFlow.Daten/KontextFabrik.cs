using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace OrderFlow.Daten;

// Nur für das Werkzeug "dotnet ef". Es braucht einen Kontext, um das
// Modell zu lesen, startet dafür aber nicht das ganze Programm.
class KontextFabrik : IDesignTimeDbContextFactory<OrderFlowKontext>
{
    public OrderFlowKontext CreateDbContext(string[] args) =>
        new(new DbContextOptionsBuilder<OrderFlowKontext>()
            .UseSqlite("Data Source=entwurf.db").Options);
}
