-- Die Tabellen von OrderFlow. Beträge stehen in Cent, weil SQLite keinen
-- exakten Dezimaltyp kennt: 499 bedeutet 4,99 Euro.

CREATE TABLE Kunden (
    Kundennummer INTEGER PRIMARY KEY,
    Name         TEXT NOT NULL,
    Strasse      TEXT NOT NULL,
    Postleitzahl TEXT NOT NULL,
    Ort          TEXT NOT NULL
);

CREATE TABLE Artikel (
    Artikelnummer TEXT NOT NULL PRIMARY KEY,
    Art           TEXT NOT NULL CHECK (Art IN ('Lager', 'Dienst')),
    Bezeichnung   TEXT NOT NULL,
    NettopreisCent INTEGER NOT NULL CHECK (NettopreisCent > 0),
    Bestand       INTEGER CHECK (Bestand >= 0)
);

CREATE TABLE Auftraege (
    Auftragsnummer INTEGER PRIMARY KEY,
    Kundennummer   INTEGER NOT NULL REFERENCES Kunden (Kundennummer),
    Datum          TEXT NOT NULL
);

CREATE TABLE Auftragspositionen (
    Id              INTEGER PRIMARY KEY,
    Auftragsnummer  INTEGER NOT NULL
                    REFERENCES Auftraege (Auftragsnummer),
    Artikelnummer   TEXT NOT NULL REFERENCES Artikel (Artikelnummer),
    Menge           INTEGER NOT NULL CHECK (Menge > 0),
    EinzelpreisCent INTEGER NOT NULL,
    RabattProzent   NUMERIC NOT NULL DEFAULT 0
);
