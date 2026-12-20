# DA.Eisbaden
Übersicht aktueller und historischer Wassertemperaturen ausgewählter Badeseen

## Rahmenbedingungen
- .Net 8, damit das auf älteren Raspberry PIs läuft

## fachliche Komponenten
- Datenbank: mariaDB, EF-generiert
- WebAPI: öffentliche Getter, Setter mit Credentials (*Credentials noch offen, siehe [Offene Punkte](#offene-punkte--bekannte-einschränkungen)*)
- Web-Frontend: mit Gewässerauswahl und dashboard-ähnlicher Übersicht
- TempCollector: liest regelmäßig die aktuellen Wassertemperaturen von einer externen Seite und speichert sie

```
 Browser ──HTTPS──▶ nginx ──┬── /eisbaden.html ─────────────▶ statische Seite
                            └── /eisbadenApi/ ──HTTP:5215──▶ DA.Eisbaden.WebAPI ──┐
                                                                                 ├──▶ MariaDB
 wassertemperatur.site ◀──HTTPS── DA.Eisbaden.TempCollector ─────────────────────┘
```

## technische Komponenten
Zur sauberen Trennung und Testbarkeit, trennen wir das System in mehrere kleinere Einzelkomponente auf.

### DA.Eisbaden.Abstractions
Enthält Interfaces (z. B. `ICurrentTimestamps` für `CreatedAt`/`ChangedAt`)
### DA.Eisbaden.Core
Enthält das Domainmodel: `WaterBody` (See), `TemperatureEntry` (Messwert), `WaterBodyImage` (Bild als `byte[]`)
### DA.Eisbaden.Infrastructure
Enthält Komponente zum Datenzugriff: `DataContext` (EF Core, MySQL-Provider). `CreatedAt`/`ChangedAt` setzt der `DataContext` beim Speichern selbst, `DateTimeOffset`-Werte werden als UTC gespeichert.
### DA.Eisbaden.WebAPI
REST-API (ASP.NET Core), siehe [API](#api). Liefert lokal zusätzlich die Seite `wwwroot/eisbaden.html` aus.
### DA.Eisbaden.TempCollector
Worker-Service, der die Temperaturen der Seen aus deren `TempLookupUrl` ausliest und speichert, siehe [TempCollector](#tempcollector).
### DA.Eisbaden.Cons.Test (tests/)
Konsolenprogramm zum Befüllen der Datenbank mit Testdaten. **Achtung: löscht die Datenbank und legt sie neu an** (`EnsureDeleted`/`EnsureCreated`). Die `Program.cs` ist per `.gitignore` ausgeschlossen, weil sie lokal einen Connection String enthält.

## Einrichtung für Entwickler

### Voraussetzungen
- .NET SDK, das `net8.0` bauen kann und das Solution-Format `.slnx` kennt (.NET SDK 9.0.200 oder neuer, bzw. Visual Studio 2022 17.13+)
- Zugriff auf eine MariaDB/MySQL (*MariaDB 11+ macht mit dem verwendeten Provider `MySql.EntityFrameworkCore` vermutlich Probleme, vgl. https://stackoverflow.com/questions/74060289*)

### Connection String: `appsettings.local.json`
Die WebAPI und der TempCollector lesen den Connection String aus einer `appsettings.local.json` neben der jeweiligen `appsettings.json`. Die Datei wird **nicht eingecheckt** (`.gitignore`) und muss pro Projekt selbst angelegt werden:

```json
{
  "ConnectionStrings": {
    "captaintrips": "Server=<host>;Database=Eisbaden_dev;UID=<user>;PWD=<passwort>"
  }
}
```

- `src/DA.Eisbaden.WebAPI/appsettings.local.json` (Pflicht, sonst startet die API nicht)
- `src/DA.Eisbaden.TempCollector/appsettings.local.json` (alternativ Umgebungsvariable `ConnectionStrings__captaintrips`)

### Datenbank
Es gibt **keine EF-Migrations**. Das Schema wird mit `EnsureCreated` angelegt, z. B. über `DA.Eisbaden.Cons.Test` (löscht vorher alles!). Änderungen am Modell, die das Schema betreffen, bedeuten deshalb: Datenbank neu anlegen oder Spalten von Hand anpassen.

Schemaänderungen für bestehende Datenbanken liegen als SQL-Skripte unter `etc/sql/` (Dateiname beginnt mit dem Datum) und müssen **vor** dem Deployment des neuen Codes ausgeführt werden:

| Skript | Inhalt |
|---|---|
| `2026-12-20_TemperatureEntry_add_Source.sql` | Spalte `TemperatureEntry.Source` (Herkunft eines Messwerts) |

### Bauen und starten
```bash
dotnet build DA.Eisbaden.slnx

# WebAPI: lauscht auf http://0.0.0.0:5215 (Kestrel-Konfiguration in appsettings.json, überschreibt launchSettings)
dotnet run --project src/DA.Eisbaden.WebAPI
#   Swagger:   http://localhost:5215/swagger   (nur im Development-Modus)
#   Frontend:  http://localhost:5215/eisbaden.html

# TempCollector: einmal laufen lassen, nur auslesen, nichts speichern
dotnet run --project src/DA.Eisbaden.TempCollector -- --once --dry-run
```

## API
Basis-URL lokal `http://localhost:5215/`, produktiv `https://<host>/eisbadenApi/`. Alle Antworten sind JSON.

| Methode | Route | Beschreibung | Antworten |
|---|---|---|---|
| GET | `api/WaterBody` | alle Seen (ohne Bilder) | 200 |
| GET | `api/WaterBody/{waterBodyID}` | ein See inkl. Bilder (Base64) | 200 |
| POST | `api/WaterBody` | See anlegen | 201 + Location, 400 |
| PUT | `api/WaterBody/{waterBodyID}` | Name/Koordinaten/... ändern | 204, 400, 404 |
| DELETE | `api/WaterBody/{waterBodyID}` | See löschen (Messwerte und Bilder per Cascade mit) | 204, 404 |
| GET | `api/WaterBody/{waterBodyID}/temperatures` | Messwerte eines Sees, nach Datum sortiert | 200, 404 |
| GET | `api/WaterBody/{waterBodyID}/temperatures/{temperatureEntryID}` | ein Messwert | 200, 404 |
| POST | `api/WaterBody/{waterBodyID}/temperatures` | Messwert anlegen | 201 + Location, 400, 404 |
| PUT | `api/WaterBody/{waterBodyID}/temperatures/{temperatureEntryID}` | Messwert ändern | 204, 400, 404 |
| DELETE | `api/WaterBody/{waterBodyID}/temperatures/{temperatureEntryID}` | Messwert löschen | 204, 404 |

Konventionen:
- Ids kommen aus der Route. Eine Id im Body ist erlaubt, darf der Route aber nicht widersprechen (sonst 400). `CreatedAt`/`ChangedAt` verwaltet der Server.
- Ein Messwert gehört immer zum See in der Route: `WaterBodyId` wird nicht serialisiert (`[JsonIgnore]`), Zugriffe auf einen Messwert über den falschen See geben 404.
- `measureDate` ist ein `DateTimeOffset` und Pflicht. Bitte immer mit Offset oder `Z` senden, ohne Offset gilt die Zeitzone des Servers.
- `source` zeigt die Herkunft eines Messwerts: `"Manual"` (von Hand) oder `"Collector"` (TempCollector). Über die API angelegte oder geänderte Werte sind immer `"Manual"`, egal was im Body steht. Damit lässt sich ein falscher Collector-Wert per PUT dauerhaft korrigieren.

```bash
curl -X POST http://localhost:5215/api/WaterBody/1/temperatures \
     -H "Content-Type: application/json" \
     -d '{"measureDate":"2026-12-19T06:00:00+01:00","tempInCelsius":3.1}'
```

## Frontend (`eisbaden.html`)
Eine einzelne HTML-Datei ohne Abhängigkeiten (`src/DA.Eisbaden.WebAPI/wwwroot/eisbaden.html`), auf Smartphones ausgelegt.
- Seeauswahl, danach aktuelle Temperatur, Verlauf, Messwert-Tabelle und Bildergalerie
- Der gewählte See steht in der URL (`eisbaden.html?see=schladitzer-see`) und kann als Lesezeichen gespeichert werden
- Die API-Adresse ermittelt die Seite selbst: auf dem öffentlichen Host `/eisbadenApi/`, lokal der eigene Pfad, als Datei (`file://`) die öffentliche API (braucht dann CORS-Header). Anpassen über `PUBLIC_HOST`/`PUBLIC_API_PATH` am Anfang des Scripts.

## TempCollector
- Läuft als Dienst: ein Durchlauf direkt beim Start, danach alle `Collector:Interval` (Standard 6 h)
- Unterstützt aktuell nur Seiten von `https://wassertemperatur.site` (liest die Blöcke „Heute“ und „Gestern“). Ändert die Seite ihr HTML, schreibt der Dienst eine Warnung ins Log und speichert nichts.
- Pro See und Tag höchstens ein Wert (gespeichert mit `Collector:MeasureTimeOfDay`, Standard 06:00 Europe/Berlin). Fehlt der Vortag, wird er aus „Gestern“ nachgetragen.
- Von Hand erfasste Werte (`Source = Manual`) werden **nie** überschrieben. Eigene Werte (`Source = Collector`) korrigiert der Collector, wenn die Quelle später etwas anderes liefert: Kurz nach Mitternacht zeigt wassertemperatur.site unter „Heute“ noch die **Prognose**, der tatsächliche Wert kommt erst im Lauf des Tages. Spätestens der „Gestern“-Wert am Folgetag ist endgültig.
- Kommandozeile: `--once` (ein Durchlauf, dann Ende, Exit-Code 1 bei Fehlern), `--dry-run` (nichts speichern)
- Einstellungen: Abschnitt `Collector` in `src/DA.Eisbaden.TempCollector/appsettings.json`

## Deployment (Raspberry Pi)
1. Veröffentlichen und kopieren:
   ```bash
   dotnet publish src/DA.Eisbaden.WebAPI -c Release -o publish/WebAPI
   dotnet publish src/DA.Eisbaden.TempCollector -c Release -o publish/TempCollector
   ```
   nach `/opt/DA.Eisbaden.WebAPI/` bzw. `/opt/DA.Eisbaden.TempCollector/`, jeweils mit `appsettings.local.json` (Rechte z. B. `640`, sie enthält das DB-Passwort). Achtung: der Publish-Ordner enthält die `appsettings.local.json` ebenfalls, also nicht weitergeben.
2. systemd-Units aus `etc/systemd/system/` nach `/etc/systemd/system/` kopieren, dann
   ```bash
   sudo systemctl daemon-reload
   sudo systemctl enable --now DA.Eisbaden.WebAPI.service DA.Eisbaden.TempCollector.service
   journalctl -u DA.Eisbaden.TempCollector.service -f
   ```
   Wichtig: `WorkingDirectory` mit großem W. systemd ignoriert falsch geschriebene Direktiven nur mit Warnung und startet dann in `/`, wo die `appsettings*.json` nicht gefunden werden.
3. nginx: Ausschnitt in `etc/nginx/sites-available/default.conf.snippet.txt`. Der abschließende `/` bei `proxy_pass` ist nötig, damit `/eisbadenApi/` vor der Weitergabe abgeschnitten wird. `eisbaden.html` liegt im Web-Root von nginx.

Die Dateien unter `etc/` werden per `.gitattributes` immer mit LF ausgecheckt, damit sie auch von Windows aus kopiert unter Linux funktionieren.

## Konventionen
- Kommentare und Log-Meldungen auf Deutsch, Code-Bezeichner auf Englisch
- Jede Klasse trägt einen `<ChangeLog>`-Kommentar (`<Create .../>`, `<Change ...>was</Change>`)
- Geheimnisse nur in `appsettings.local.json`, niemals in eingecheckten Dateien

## Offene Punkte / bekannte Einschränkungen
- **Schreibende Endpunkte sind nicht geschützt.** POST/PUT/DELETE gehen ohne Anmeldung. Bis es Credentials gibt, sollte nginx von außen nur `GET`/`OPTIONS` durchlassen (`limit_except GET OPTIONS { deny all; }`).
- Für Bilder gibt es noch keine eigenen Endpunkte, sie kommen nur über `GET api/WaterBody/{id}` (je Bild ~1 MB Base64).
- Keine EF-Migrations (siehe [Datenbank](#datenbank)).
- Die Werte von wassertemperatur.site sind Schätzungen der Seite, keine eigenen Messungen, erfahrungsgemäß sind die Werte aber durchaus realistisch.
