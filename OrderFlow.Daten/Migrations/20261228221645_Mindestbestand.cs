using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OrderFlow.Daten.Migrations
{
    /// <inheritdoc />
    public partial class Mindestbestand : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Mindestbestand",
                table: "Artikel",
                type: "INTEGER",
                nullable: true);

            // Von Hand ergänzt: Für vorhandene Lagerartikel gilt der
            // Wert, der bisher fest im Programm stand.
            migrationBuilder.Sql(
                "UPDATE Artikel SET Mindestbestand = 10 " +
                "WHERE Art = 'Lager'");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Mindestbestand",
                table: "Artikel");
        }
    }
}
