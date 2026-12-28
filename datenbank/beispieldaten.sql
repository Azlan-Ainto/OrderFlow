-- Dieselben Kunden, Artikel und Aufträge wie in Beispieldaten.cs.

INSERT INTO Kunden (Kundennummer, Name, Strasse, Postleitzahl, Ort)
VALUES
    (10001, 'Hausverwaltung Berg', 'Musterweg 4', '58000', 'Hagen'),
    (10002, 'Bäckerei Yilmaz', 'Musterallee 17', '44000', 'Dortmund'),
    (10003, 'Zahnarztpraxis Lindner', 'Musterplatz 2', '45000', 'Essen'),
    (10004, 'Café Rosenow', 'Musterstraße 9', '58000', 'Hagen');

INSERT INTO Artikel
    (Artikelnummer, Art, Bezeichnung, NettopreisCent, Bestand)
VALUES
    ('A-1001', 'Lager', 'LED-Lampe E27', 499, 30),
    ('A-1002', 'Lager', 'Steckdose weiß', 345, 26),
    ('A-1003', 'Lager', 'Kabel NYM-J 50 m', 3990, 5),
    ('A-1004', 'Lager', 'Lichtschalter', 400, 20),
    ('A-1005', 'Lager', 'Rauchmelder', 1990, 2),
    ('A-1006', 'Lager', 'Bewegungsmelder', 2450, 0),
    ('D-2001', 'Dienst', 'Montagestunde', 5850, NULL);

INSERT INTO Auftraege (Auftragsnummer, Kundennummer, Datum)
VALUES
    (1001, 10001, '2026-11-05'),
    (1002, 10002, '2026-11-19'),
    (1003, 10001, '2026-12-03'),
    (1004, 10003, '2026-12-10'),
    (1005, 10001, '2026-12-17'),
    (1006, 10002, '2027-01-07');

INSERT INTO Auftragspositionen
    (Auftragsnummer, Artikelnummer, Menge, EinzelpreisCent, RabattProzent)
VALUES
    (1001, 'A-1001', 30, 499, 2),
    (1001, 'D-2001', 4, 5850, 0),
    (1002, 'A-1002', 12, 345, 2),
    (1002, 'D-2001', 2, 5850, 0),
    (1003, 'A-1003', 3, 3990, 0),
    (1003, 'D-2001', 6, 5850, 0),
    (1004, 'A-1004', 10, 400, 2),
    (1004, 'A-1002', 10, 345, 2),
    (1004, 'D-2001', 8, 5850, 0),
    (1005, 'A-1001', 50, 499, 5),
    (1005, 'A-1005', 8, 1990, 0),
    (1006, 'A-1001', 10, 499, 2),
    (1006, 'A-1005', 2, 1990, 0);
