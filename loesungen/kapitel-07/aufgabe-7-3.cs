// Aufgabe 7.3: Zeitraum als record
Zeitraum urlaub = new(new DateOnly(2027, 7, 5), new DateOnly(2027, 7, 16));
Zeitraum kopie = new(new DateOnly(2027, 7, 5), new DateOnly(2027, 7, 16));
Zeitraum verlaengert = urlaub with { Bis = new DateOnly(2027, 7, 23) };

Console.WriteLine(urlaub == kopie);
Console.WriteLine(urlaub.Tage);
Console.WriteLine(verlaengert.Tage);

record Zeitraum(DateOnly Von, DateOnly Bis)
{
    // Erster und letzter Tag zählen beide mit, daher + 1.
    public int Tage => Bis.DayNumber - Von.DayNumber + 1;
}
