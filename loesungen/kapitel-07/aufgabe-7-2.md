# Aufgabe 7.2: Leihgeräte

Neue Datei `Leihgeraet.cs`:

    namespace OrderFlow.Konsole;

    class Leihgeraet : Artikel
    {
        public bool IstVerliehen { get; private set; }

        public override string Einheit => "Tage";

        public override string Verfuegbarkeit =>
            IstVerliehen ? "verliehen" : "verfügbar";

        public Leihgeraet(
            string artikelnummer, string bezeichnung, decimal nettopreis)
            : base(artikelnummer, bezeichnung, nettopreis)
        {
        }

        // Die Menge sind Miettage. Das Gerät selbst gibt es nur einmal.
        public override bool VersucheEntnahme(int menge)
        {
            if (IstVerliehen)
            {
                return false;
            }

            IstVerliehen = true;
            return true;
        }

        public void NimmZurueck() => IstVerliehen = false;
    }

In `Beispieldaten.cs` genügt eine zusätzliche Zeile:

    new Leihgeraet("L-3001", "Bohrhammer", 24.00m)

An `Auftrag`, `Auftragsposition`, `Lager` und `Anzeige` musst du nichts ändern. Sie kennen nur `Artikel`, und ein Leihgerät ist einer.
