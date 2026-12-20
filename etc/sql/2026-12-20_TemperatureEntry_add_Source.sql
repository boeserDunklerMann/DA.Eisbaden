-- ChangeLog: Create 20.12.2026 Claude
-- Neue Spalte TemperatureEntry.Source (Herkunft eines Messwerts), siehe DA.Eisbaden.Core.Domain.TemperatureSource:
--   0 = Manual    (von Hand erfasst, API/Testdaten)  -> der TempCollector fasst solche Werte nie an
--   1 = Collector (vom TempCollector gespeichert)    -> der TempCollector darf sie korrigieren
--
-- Nur für bestehende Datenbanken nötig. Eine per EnsureCreated neu angelegte DB hat die Spalte schon.
-- Einmalig ausführen, z. B.:  mysql -h <host> -u <user> -p Eisbaden_dev < 2026-12-20_TemperatureEntry_add_Source.sql

ALTER TABLE `TemperatureEntry`
    ADD COLUMN `Source` INT NOT NULL DEFAULT 0 AFTER `TempInCelsius`;

-- Alle bestehenden Werte gelten damit als "von Hand". Die Werte, die der TempCollector schon gespeichert hat,
-- müssen danach einmalig als Collector-Werte markiert werden, damit er sie korrigieren darf.
-- Für Eisbaden_dev (Stand 20.12.2026) sind das die Ids 14-19:
--   14, 15  Markkleeberger See, 19./18.12. (Heute/Gestern beim ersten Lauf nach dem Anlegen des Sees)
--   16-19   alle vier Seen, 20.12. (16 = Schladitzer See mit der Prognose 3.2 statt 3.1)
-- In anderen Datenbanken die Ids vorher prüfen!
UPDATE `TemperatureEntry` SET `Source` = 1 WHERE `Id` IN (14, 15, 16, 17, 18, 19);
