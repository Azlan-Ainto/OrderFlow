// Aufgabe 4.2: Artikelnummern prüfen (Muster A-1234)
Console.WriteLine(IstGueltigeArtikelnummer("A-1042"));
Console.WriteLine(IstGueltigeArtikelnummer("A-10X2"));
Console.WriteLine(IstGueltigeArtikelnummer("B-1042"));
Console.WriteLine(IstGueltigeArtikelnummer("A-104"));

static bool IstGueltigeArtikelnummer(string artikelnummer)
{
    // Die Länge zuerst: Danach ist sicher, dass genau vier Zeichen
    // hinter dem Bindestrich stehen.
    if (artikelnummer.Length != 6 || !artikelnummer.StartsWith("A-"))
    {
        return false;
    }

    foreach (char zeichen in artikelnummer[2..])
    {
        if (!char.IsAsciiDigit(zeichen))
        {
            return false;
        }
    }

    return true;
}
