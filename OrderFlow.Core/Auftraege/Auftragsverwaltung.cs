namespace OrderFlow.Core;

// Hier steht, was im Betrieb passiert, wenn ein Auftrag angenommen
// wird. Ob der Auftrag aus der Konsole, aus einer App oder aus einer
// Datei kommt, spielt keine Rolle.
public class Auftragsverwaltung
{
    readonly List<Auftrag> auftraege = [];

    public IReadOnlyCollection<Auftrag> AlleAuftraege => auftraege;

    public void NimmAn(Auftrag auftrag)
    {
        if (auftrag.Positionen.Count == 0)
        {
            throw new GeschaeftsregelException(
                "Ein Auftrag braucht mindestens eine Position.");
        }

        auftraege.Add(auftrag);
        auftrag.Kunde.VermerkeAuftrag();
    }
}
