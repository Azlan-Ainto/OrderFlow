using System.Globalization;
using Microsoft.Extensions.Logging.Abstractions;
using OrderFlow.Core;

namespace OrderFlow.Tests;

public class ArtikelimportTests
{
    [Fact]
    public async Task Fehlerhafte_Zeilen_werden_uebersprungen()
    {
        List<Artikel> artikel = await LadeAsync("""
            Nummer;Art;Bezeichnung;Nettopreis;Bestand
            A-1;Lager;Lampe;4,99;120
            A-2;Lager;Schalter;vier Euro;30
            A-3;Lager;Melder;19,90;-2
            A-4;Lager;Kabel;24,50
            D-1;Dienst;Montage;58,50;
            """);

        Assert.Equal(
            ["A-1", "D-1"], artikel.Select(a => a.Artikelnummer));
    }

    [Theory]
    [InlineData("de-DE")]
    [InlineData("en-US")]
    public async Task Deutsche_Preise_gelten_auf_jedem_Rechner(
        string sprache)
    {
        CultureInfo vorher = CultureInfo.CurrentCulture;
        CultureInfo.CurrentCulture = new CultureInfo(sprache);
        try
        {
            List<Artikel> artikel = await LadeAsync("""
                Nummer;Art;Bezeichnung;Nettopreis;Bestand
                A-1;Lager;Lampe;4,99;120
                """);

            Assert.Equal(4.99m, Assert.Single(artikel).Nettopreis);
        }
        finally
        {
            CultureInfo.CurrentCulture = vorher;
        }
    }

    static async Task<List<Artikel>> LadeAsync(string text)
    {
        Artikelimport import = new(NullLogger<Artikelimport>.Instance);
        using StringReader quelle = new(text);
        return await import.LadeAsync(quelle, "test.csv");
    }
}
