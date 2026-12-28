-- Aufgabe 13.1: Fünf Abfragen

-- 1. Alle Kunden aus Hagen, nach Name sortiert
SELECT Kundennummer, Name
FROM Kunden
WHERE Ort = 'Hagen'
ORDER BY Name;

-- 2. Der billigste Artikel, der auf Lager ist
SELECT Bezeichnung, NettopreisCent
FROM Artikel
WHERE Bestand > 0
ORDER BY NettopreisCent
LIMIT 1;

-- 3. Zahl der Aufträge je Kunde, auch wenn es keine gibt.
-- COUNT(*) würde beim Café Rosenow die leere Zeile mitzählen.
SELECT k.Name, COUNT(a.Auftragsnummer) AS Auftraege
FROM Kunden k
LEFT JOIN Auftraege a ON a.Kundennummer = k.Kundennummer
GROUP BY k.Kundennummer
ORDER BY Auftraege DESC, k.Name;

-- 4. Artikel, die noch nie verkauft wurden
SELECT a.Bezeichnung
FROM Artikel a
LEFT JOIN Auftragspositionen p ON p.Artikelnummer = a.Artikelnummer
WHERE p.Id IS NULL;

-- 5. Montagestunden je Kunde
SELECT k.Name, SUM(p.Menge) AS Stunden
FROM Kunden k
JOIN Auftraege a ON a.Kundennummer = k.Kundennummer
JOIN Auftragspositionen p ON p.Auftragsnummer = a.Auftragsnummer
WHERE p.Artikelnummer = 'D-2001'
GROUP BY k.Kundennummer
ORDER BY Stunden DESC;
