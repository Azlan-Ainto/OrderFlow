#:package Microsoft.Extensions.DependencyInjection@11.0.1

// Aufgabe 11.1: Vorhersage
//
// Zettel ist Singleton: Es gibt ihn nur einmal, beide Kassen teilen
// ihn sich. Kasse ist Transient: Jede Anfrage liefert eine neue.
// Deshalb zählt der Zettel bis 3, obwohl zwei Kassen beteiligt sind.
using Microsoft.Extensions.DependencyInjection;

ServiceCollection dienste = new();
dienste.AddSingleton<Zettel>();
dienste.AddTransient<Kasse>();
using ServiceProvider anbieter = dienste.BuildServiceProvider();

Kasse vorn = anbieter.GetRequiredService<Kasse>();
Kasse hinten = anbieter.GetRequiredService<Kasse>();

vorn.Verkaufe();
hinten.Verkaufe();
hinten.Verkaufe();

Console.WriteLine(vorn == hinten);
Console.WriteLine(anbieter.GetRequiredService<Zettel>().Striche);

class Zettel
{
    public int Striche { get; set; }
}

class Kasse(Zettel zettel)
{
    public void Verkaufe() => zettel.Striche++;
}
