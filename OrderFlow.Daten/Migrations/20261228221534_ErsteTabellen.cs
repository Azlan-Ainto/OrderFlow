using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OrderFlow.Daten.Migrations
{
    /// <inheritdoc />
    public partial class ErsteTabellen : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Artikel",
                columns: table => new
                {
                    Artikelnummer = table.Column<string>(type: "TEXT", nullable: false, collation: "NOCASE"),
                    Bezeichnung = table.Column<string>(type: "TEXT", nullable: false),
                    NettopreisCent = table.Column<long>(type: "INTEGER", nullable: false),
                    Art = table.Column<string>(type: "TEXT", maxLength: 8, nullable: false),
                    Bestand = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Artikel", x => x.Artikelnummer);
                    table.CheckConstraint("CK_Artikel_Bestand", "\"Bestand\" >= 0");
                });

            migrationBuilder.CreateTable(
                name: "Kunden",
                columns: table => new
                {
                    Kundennummer = table.Column<int>(type: "INTEGER", nullable: false),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    AnzahlAuftraege = table.Column<int>(type: "INTEGER", nullable: false),
                    Ort = table.Column<string>(type: "TEXT", nullable: false),
                    Postleitzahl = table.Column<string>(type: "TEXT", nullable: false),
                    Strasse = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Kunden", x => x.Kundennummer);
                });

            migrationBuilder.CreateTable(
                name: "Auftraege",
                columns: table => new
                {
                    Auftragsnummer = table.Column<int>(type: "INTEGER", nullable: false),
                    Datum = table.Column<DateOnly>(type: "TEXT", nullable: false),
                    Kundennummer = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Auftraege", x => x.Auftragsnummer);
                    table.ForeignKey(
                        name: "FK_Auftraege_Kunden_Kundennummer",
                        column: x => x.Kundennummer,
                        principalTable: "Kunden",
                        principalColumn: "Kundennummer",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Auftragspositionen",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Artikelnummer = table.Column<string>(type: "TEXT", nullable: false),
                    Menge = table.Column<int>(type: "INTEGER", nullable: false),
                    EinzelpreisCent = table.Column<long>(type: "INTEGER", nullable: false),
                    RabattProzent = table.Column<double>(type: "NUMERIC", nullable: false),
                    Auftragsnummer = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Auftragspositionen", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Auftragspositionen_Artikel_Artikelnummer",
                        column: x => x.Artikelnummer,
                        principalTable: "Artikel",
                        principalColumn: "Artikelnummer",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Auftragspositionen_Auftraege_Auftragsnummer",
                        column: x => x.Auftragsnummer,
                        principalTable: "Auftraege",
                        principalColumn: "Auftragsnummer",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Auftraege_Kundennummer",
                table: "Auftraege",
                column: "Kundennummer");

            migrationBuilder.CreateIndex(
                name: "IX_Auftragspositionen_Artikelnummer",
                table: "Auftragspositionen",
                column: "Artikelnummer");

            migrationBuilder.CreateIndex(
                name: "IX_Auftragspositionen_Auftragsnummer",
                table: "Auftragspositionen",
                column: "Auftragsnummer");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Auftragspositionen");

            migrationBuilder.DropTable(
                name: "Artikel");

            migrationBuilder.DropTable(
                name: "Auftraege");

            migrationBuilder.DropTable(
                name: "Kunden");
        }
    }
}
