# Aufgabe 8.1: Was läuft wann?

Die Ausgabe lautet:

    Anfang
    Fehler
    Aufräumen
    Ende

`int.Parse("zwölf")` löst eine `FormatException` aus. Die Zeile „Geschafft“ wird deshalb übersprungen. Der passende `catch`-Block läuft, danach `finally`. Weil die Ausnahme behandelt wurde, geht es hinter dem ganzen Block normal weiter.

Mit `"12"` erscheint `Anfang`, `Geschafft`, `Aufräumen`, `Ende`. `finally` läuft in beiden Fällen.
