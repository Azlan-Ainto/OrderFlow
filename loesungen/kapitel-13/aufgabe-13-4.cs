#:package Microsoft.Data.Sqlite@10.0.16

// Aufgabe 13.4: Kundensuche mit Parameter
using Microsoft.Data.Sqlite;

using SqliteConnection verbindung = new("Data Source=:memory:");
verbindung.Open();
using (SqliteCommand anlegen = verbindung.CreateCommand())
{
    anlegen.CommandText = """
        CREATE TABLE Kunden (Kundennummer INTEGER PRIMARY KEY, Name TEXT);
        INSERT INTO Kunden VALUES
            (10001, 'Hausverwaltung Berg'), (10002, 'Bäckerei Yilmaz'),
            (10003, 'Zahnarztpraxis O''Brien');
        """;
    anlegen.ExecuteNonQuery();
}

SucheKunden("berg");
SucheKunden("O'Brien");
SucheKunden("x' OR '1'='1");

void SucheKunden(string suchtext)
{
    using SqliteCommand befehl = verbindung.CreateCommand();
    befehl.CommandText =
        "SELECT Kundennummer, Name FROM Kunden WHERE Name LIKE $muster";

    // Die Prozentzeichen gehören zum Wert, nicht in den SQL-Text.
    befehl.Parameters.AddWithValue("$muster", $"%{suchtext}%");

    Console.WriteLine($"Suche nach: {suchtext}");
    using SqliteDataReader leser = befehl.ExecuteReader();
    while (leser.Read())
    {
        Console.WriteLine($"  {leser.GetInt32(0)} {leser.GetString(1)}");
    }
}
