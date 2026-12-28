namespace OrderFlow.Konsole;

class Dienstleistung : Artikel
{
    public override string Einheit => "Std.";

    public override string Verfuegbarkeit => "nach Absprache";

    public Dienstleistung(
        string artikelnummer, string bezeichnung, decimal nettopreis)
        : base(artikelnummer, bezeichnung, nettopreis)
    {
    }

    // Stunden liegen nicht im Regal, es gibt also nichts abzubuchen.
    public override bool VersucheEntnahme(int menge) => true;

    // Arbeitszeit wird nicht billiger, wenn man mehr davon kauft.
    public override decimal ErmittleRabattsatz(
        int menge, IRabattregel rabattregel) => 0m;
}
