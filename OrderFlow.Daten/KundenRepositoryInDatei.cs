using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;
using OrderFlow.Core;

namespace OrderFlow.Daten;

// Speichert alle Kunden in einer JSON-Datei. Das reicht für einen
// Benutzer und einige Hundert Kunden.
public class KundenRepositoryInDatei : IKundenRepository
{
    const int ErsteNummer = 10001;

    // Ohne den Encoder stünde "Caf\u00E9" statt "Café" in der Datei.
    static readonly JsonSerializerOptions Format = new()
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.Create(UnicodeRanges.All)
    };

    readonly string pfad;
    readonly Dictionary<int, Kunde> kundenNachNummer;

    public KundenRepositoryInDatei(string pfad)
    {
        this.pfad = pfad;
        kundenNachNummer = LiesDatei()
            .ToDictionary(kunde => kunde.Kundennummer);
    }

    public IReadOnlyCollection<Kunde> LadeAlle() =>
        kundenNachNummer.Values;

    public Kunde? Finde(int kundennummer) =>
        kundenNachNummer.GetValueOrDefault(kundennummer);

    public void FuegeHinzu(Kunde kunde)
    {
        // Nicht einfach zählen: Fehlt in der Datei ein Eintrag, wäre die
        // nächste Nummer sonst schon vergeben.
        int hoechste = kundenNachNummer.Keys
            .DefaultIfEmpty(ErsteNummer - 1).Max();
        kunde.WeiseNummerZu(hoechste + 1);
        kundenNachNummer.Add(kunde.Kundennummer, kunde);
        SchreibeDatei();
    }

    public void Aktualisiere(Kunde kunde) => SchreibeDatei();

    List<Kunde> LiesDatei()
    {
        if (!File.Exists(pfad))
        {
            return [];
        }

        List<Kundensatz> saetze = JsonSerializer
            .Deserialize<List<Kundensatz>>(File.ReadAllText(pfad)) ?? [];
        return saetze.Select(satz => satz.AlsKunde()).ToList();
    }

    // Erst daneben schreiben, dann austauschen: Bricht das Schreiben ab,
    // ist die alte Datei noch da.
    void SchreibeDatei()
    {
        IEnumerable<Kundensatz> saetze =
            kundenNachNummer.Values.Select(Kundensatz.Aus);

        string zwischenablage = pfad + ".neu";
        File.WriteAllText(
            zwischenablage, JsonSerializer.Serialize(saetze, Format));
        File.Move(zwischenablage, pfad, overwrite: true);
    }

    // Die Form, in der ein Kunde in der Datei steht. Kunde selbst muss
    // dadurch nichts über Dateien wissen.
    record Kundensatz(
        int Kundennummer, string Name, Adresse Adresse, int AnzahlAuftraege)
    {
        public static Kundensatz Aus(Kunde kunde) =>
            new(kunde.Kundennummer, kunde.Name, kunde.Adresse,
                kunde.AnzahlAuftraege);

        public Kunde AlsKunde()
        {
            Kunde kunde = new(Name, Adresse, AnzahlAuftraege);
            kunde.WeiseNummerZu(Kundennummer);
            return kunde;
        }
    }
}
