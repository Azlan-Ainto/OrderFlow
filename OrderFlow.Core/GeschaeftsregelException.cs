namespace OrderFlow.Core;

// Eine Regel des Betriebs wurde verletzt. Die Meldung ist für den
// Benutzer geschrieben und darf auf dem Bildschirm erscheinen.
public class GeschaeftsregelException : Exception
{
    public GeschaeftsregelException(string meldung) : base(meldung)
    {
    }
}
