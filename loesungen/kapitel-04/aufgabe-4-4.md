# Aufgabe 4.4: Der zweite Käfer

Der Fehler steckt im Branch `kapitel-04-fehlersuche` in `Lager.cs`:

    if (neuerBestand <= 0)

Beim Abgang von 12 Stück ist `neuerBestand` genau 0. Die Bedingung ist damit wahr, und die Buchung wird abgelehnt. Ein leeres Lager ist aber erlaubt, erst ein negativer Bestand nicht. Richtig ist:

    if (neuerBestand < 0)

Typisch für diesen Fehler: Er zeigt sich nur am Grenzwert. Mit einem Abgang von 11 oder 13 Stück wäre er nie aufgefallen.
