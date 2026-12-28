namespace OrderFlow.Konsole;

static class Lager
{
    const int Mindestbestand = 10;

    // Gebucht wird nur, wenn genug da ist. Der Aufrufer erfährt am
    // Rückgabewert, ob es geklappt hat, und entscheidet über die Meldung.
    public static bool VersucheBuchung(
        int bestand, int bewegung, out int neuerBestand)
    {
        neuerBestand = bestand + bewegung;
        if (neuerBestand <= 0)
        {
            neuerBestand = bestand;
            return false;
        }

        return true;
    }

    public static string ErmittleStatus(int bestand)
    {
        if (bestand == 0)
        {
            return "ausverkauft";
        }

        return bestand < Mindestbestand
            ? "bald nachbestellen"
            : "ausreichend";
    }
}
