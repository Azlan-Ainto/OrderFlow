-- Aufgabe 13.3: Lieferanten
-- Ein Lieferant liefert viele Artikel, und ein Artikel kommt von vielen
-- Lieferanten. Dazwischen braucht es eine eigene Tabelle.

CREATE TABLE Lieferanten (
    Lieferantennummer INTEGER PRIMARY KEY,
    Name              TEXT NOT NULL UNIQUE
);

CREATE TABLE Angebote (
    Lieferantennummer INTEGER NOT NULL
                      REFERENCES Lieferanten (Lieferantennummer),
    Artikelnummer     TEXT NOT NULL REFERENCES Artikel (Artikelnummer),
    EinkaufspreisCent INTEGER NOT NULL CHECK (EinkaufspreisCent > 0),
    -- Jeder Lieferant bietet jeden Artikel höchstens einmal an.
    PRIMARY KEY (Lieferantennummer, Artikelnummer)
);

INSERT INTO Lieferanten (Lieferantennummer, Name)
VALUES (1, 'Kabel und Co.'), (2, 'Lichthaus Nord');

INSERT INTO Angebote (Lieferantennummer, Artikelnummer, EinkaufspreisCent)
VALUES
    (1, 'A-1003', 2890),
    (1, 'A-1002', 210),
    (2, 'A-1001', 260),
    (2, 'A-1002', 195);

-- Der günstigste Preis je Artikel. SQLite liefert bei MIN die übrigen
-- Spalten aus derselben Zeile. Andere Datenbanken lehnen das ab.
SELECT a.Bezeichnung, l.Name, MIN(g.EinkaufspreisCent) AS Cent
FROM Angebote g
JOIN Artikel a ON a.Artikelnummer = g.Artikelnummer
JOIN Lieferanten l ON l.Lieferantennummer = g.Lieferantennummer
GROUP BY g.Artikelnummer
ORDER BY a.Bezeichnung;
