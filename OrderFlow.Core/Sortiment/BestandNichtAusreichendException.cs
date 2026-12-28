namespace OrderFlow.Core;

public class BestandNichtAusreichendException : GeschaeftsregelException
{
    public string Artikelnummer { get; }
    public int Bestand { get; }
    public int Angefordert { get; }

    public BestandNichtAusreichendException(
        Lagerartikel artikel, int angefordert)
        : base($"{artikel.Bezeichnung}: {angefordert} angefordert, " +
            $"aber nur {artikel.Bestand} auf Lager.")
    {
        Artikelnummer = artikel.Artikelnummer;
        Bestand = artikel.Bestand;
        Angefordert = angefordert;
    }
}
