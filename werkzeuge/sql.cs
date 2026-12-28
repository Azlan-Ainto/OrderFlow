#:package Microsoft.Data.Sqlite@10.0.16

// Eine kleine SQL-Konsole für SQLite. Start aus dem Hauptordner:
//
//   dotnet run werkzeuge/sql.cs uebung.db
//
// Gibt es die Datei noch nicht, wird sie angelegt. Eine Anweisung darf
// über mehrere Zeilen gehen und endet mit einem Semikolon.
using System.Text;
using Microsoft.Data.Sqlite;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

string datenbank = args.Length > 0 ? args[0] : "uebung.db";
using SqliteConnection verbindung = new($"Data Source={datenbank}");
verbindung.Open();

// Kommt die Eingabe aus einer Datei, stören die Eingabezeichen nur.
bool mitMensch = !Console.IsInputRedirected;
if (mitMensch)
{
    Console.WriteLine($"{datenbank} ist geöffnet.");
    Console.WriteLine(".lies DATEI  führt eine SQL-Datei aus");
    Console.WriteLine(".ende        beendet das Programm");
}

StringBuilder anweisung = new();
while (true)
{
    if (mitMensch)
    {
        Console.Write(anweisung.Length == 0 ? "SQL> " : "  -> ");
    }

    string? zeile = Console.ReadLine();
    if (zeile is null or ".ende")
    {
        return;
    }

    if (zeile.StartsWith(".lies "))
    {
        LiesDatei(zeile[6..].Trim());
        continue;
    }

    anweisung.AppendLine(zeile);
    if (zeile.TrimEnd().EndsWith(';'))
    {
        FuehreAus(anweisung.ToString());
        anweisung.Clear();
    }
}

void LiesDatei(string pfad)
{
    if (File.Exists(pfad))
    {
        FuehreAus(File.ReadAllText(pfad));
    }
    else
    {
        Console.WriteLine($"{pfad} gibt es nicht.");
    }
}

void FuehreAus(string sql)
{
    try
    {
        using SqliteCommand befehl = verbindung.CreateCommand();
        befehl.CommandText = sql;
        using SqliteDataReader leser = befehl.ExecuteReader();

        bool mitTabelle = false;
        do
        {
            if (leser.FieldCount > 0)
            {
                mitTabelle = true;
                ZeigeTabelle(leser);
            }
        } while (leser.NextResult());

        if (!mitTabelle)
        {
            string erstesWort = sql.Split((char[]?)null,
                StringSplitOptions.RemoveEmptyEntries)[0].ToUpper();
            Console.WriteLine(
                erstesWort is "INSERT" or "UPDATE" or "DELETE"
                    ? $"{leser.RecordsAffected} Zeile(n) geändert"
                    : "Fertig.");
        }
    }
    catch (SqliteException fehler)
    {
        Console.WriteLine(fehler.Message);
    }
}

void ZeigeTabelle(SqliteDataReader leser)
{
    string[] titel = Enumerable.Range(0, leser.FieldCount)
        .Select(leser.GetName).ToArray();
    bool[] istZahl = new bool[titel.Length];
    List<string[]> zeilen = [];

    while (leser.Read())
    {
        string[] zeile = new string[titel.Length];
        for (int i = 0; i < titel.Length; i++)
        {
            object wert = leser.GetValue(i);
            istZahl[i] |= wert is long or double;
            zeile[i] = wert is DBNull ? "NULL" : $"{wert}";
        }
        zeilen.Add(zeile);
    }

    int[] breiten = titel.Select((t, i) => zeilen
        .Select(zeile => zeile[i].Length).Append(t.Length).Max())
        .ToArray();

    SchreibeZeile(titel);
    Console.WriteLine(
        string.Join("  ", breiten.Select(b => new string('-', b))));
    zeilen.ForEach(SchreibeZeile);
    if (zeilen.Count == 0)
    {
        Console.WriteLine("(keine Zeilen)");
    }

    // Zahlen rechtsbündig, Texte linksbündig
    void SchreibeZeile(string[] werte) => Console.WriteLine(
        string.Join("  ", werte.Select((wert, i) => istZahl[i]
            ? wert.PadLeft(breiten[i])
            : wert.PadRight(breiten[i]))).TrimEnd());
}
