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

## Deployment auf Linux (z. B. Raspberry Pi)
Beschrieben für ein Debian-basiertes System (Raspberry Pi OS, Ubuntu, …) mit systemd. Produktiv laufen beide Dienste auf demselben Rechner:

```
Browser ──https──> nginx ──/eisbadenApi/──> WebAPI (Kestrel, :5215) ──┐
                     └── eisbaden.html (Web-Root)                       ├──> MariaDB/MySQL
                                   TempCollector (systemd, alle 6 h) ───┘
```

nginx und die Datenbank dürfen auch auf anderen Rechnern laufen. Dann `proxy_pass` und den Connection String anpassen.

### 1. Einmalig: Laufzeit installieren
Auf dem Zielrechner wird nur die **ASP.NET Core Runtime 8** gebraucht, kein SDK. Sie enthält auch die .NET Runtime für den TempCollector. Raspberry Pi ab Modell 3 mit 64-Bit-OS ist `arm64`. Mit 32-Bit-OS funktioniert es auch (`arm`), das Install-Skript erkennt die Architektur selbst.

```bash
curl -sSL https://dot.net/v1/dotnet-install.sh -o dotnet-install.sh
sudo bash dotnet-install.sh --channel 8.0 --runtime aspnetcore --install-dir /usr/share/aspnet8.0
/usr/share/aspnet8.0/dotnet --list-runtimes     # Microsoft.AspNetCore.App 8.0.x und Microsoft.NETCore.App 8.0.x
```

Die systemd-Units erwarten `dotnet` unter `/usr/share/aspnet8.0/dotnet`. Liegt es woanders, z. B. aus einem Distributionspaket (`command -v dotnet`), den Pfad in `ExecStart` beider Units anpassen.

### 2. Bauen (auf dem Entwicklerrechner)
```bash
dotnet publish src/DA.Eisbaden.WebAPI        -c Release -o publish/WebAPI
dotnet publish src/DA.Eisbaden.TempCollector -c Release -o publish/TempCollector
```

- Die Ausgabe ist framework-abhängig und plattformneutral. Sie läuft unverändert auf x64, arm64 und arm, eine Runtime-ID (`-r`) ist nicht nötig.
- Die Ordner `publish/` und `bin/` nie weitergeben. Liegt im Projekt eine `appsettings.local.json`, wird sie mitkopiert und enthält das DB-Passwort.

### 3. Einmalig: Zielordner und Connection String
```bash
sudo mkdir -p /opt/DA.Eisbaden.WebAPI /opt/DA.Eisbaden.TempCollector
```

In **beide** Ordner gehört eine `appsettings.local.json`, siehe [Connection String](#connection-string-appsettingslocaljson). Für den Raspi zeigt sie auf die produktive Datenbank.

```bash
sudo chmod 640 /opt/DA.Eisbaden.*/appsettings.local.json
```

### 4. Dateien kopieren
Vom Entwicklerrechner aus, z. B. mit `rsync`. `--delete` räumt alte Dateien weg, das `--exclude` schützt die `appsettings.local.json` auf dem Zielrechner:

```bash
rsync -av --delete --exclude appsettings.local.json publish/WebAPI/        pi@<raspi>:/tmp/eisbaden-webapi/
rsync -av --delete --exclude appsettings.local.json publish/TempCollector/ pi@<raspi>:/tmp/eisbaden-collector/
# auf dem Raspi:
sudo rsync -a --delete --exclude appsettings.local.json /tmp/eisbaden-webapi/    /opt/DA.Eisbaden.WebAPI/
sudo rsync -a --delete --exclude appsettings.local.json /tmp/eisbaden-collector/ /opt/DA.Eisbaden.TempCollector/
```

Ohne `rsync`, z. B. von Windows aus, geht es auch mit `scp -r` oder WinSCP. Dabei die `appsettings.local.json` aus dem Publish-Ordner nicht mitkopieren.

### 5. Einmalig: systemd-Dienste
```bash
sudo cp etc/systemd/system/DA.Eisbaden.WebAPI.service etc/systemd/system/DA.Eisbaden.TempCollector.service /etc/systemd/system/
sudo systemctl daemon-reload
sudo systemctl enable --now DA.Eisbaden.WebAPI.service DA.Eisbaden.TempCollector.service
```

- **`WorkingDirectory`** mit großem W. Falsch geschriebene Direktiven ignoriert systemd nur mit Warnung, der Dienst startet dann in `/` und findet die `appsettings*.json` nicht. Fehlerbild: *„The configuration file 'appsettings.local.json' was not found … '/appsettings.local.json'“*.
- Der TempCollector ist `Type=notify` und meldet sich selbst bei systemd. Ein `systemctl start` wartet, bis er bereit ist.
- Beide Units laufen ohne `User=`, also als root. Wer das nicht will: einen Systembenutzer anlegen (`sudo useradd -r -s /usr/sbin/nologin eisbaden`), in beiden Units `User=eisbaden` eintragen und die Ordner unter `/opt` diesem Benutzer lesbar machen.

### 6. Einmalig: nginx
Der Ausschnitt für den `server`-Block liegt in `etc/nginx/sites-available/default.conf.snippet.txt`. IP und Port bei `proxy_pass` an den Rechner der WebAPI anpassen.

- Der **abschließende `/`** bei `proxy_pass` ist nötig. Nur damit schneidet nginx `/eisbadenApi/` ab, bevor er die Anfrage an die WebAPI weitergibt.
- `eisbaden.html` aus `src/DA.Eisbaden.WebAPI/wwwroot/` in den Web-Root von nginx kopieren, z. B. `/var/www/html/`. Die Seite findet die API auf dem öffentlichen Host selbst, siehe [Frontend](#frontend-eisbadenhtml).
- CORS-Header sind nur nötig, wenn die Seite von einer anderen Adresse aus die API aufruft, z. B. als lokale Datei (`file://`).

```bash
sudo nginx -t && sudo systemctl reload nginx
```

### 7. Prüfen
```bash
systemctl status DA.Eisbaden.WebAPI.service DA.Eisbaden.TempCollector.service
curl -s http://localhost:5215/api/WaterBody | head -c 300             # direkt an Kestrel
curl -s https://<host>/eisbadenApi/api/WaterBody | head -c 300        # über nginx
journalctl -u DA.Eisbaden.TempCollector.service -n 30                 # erster Durchlauf direkt nach dem Start
journalctl -u DA.Eisbaden.WebAPI.service -f
```

Den TempCollector kann man auf dem Zielrechner auch von Hand laufen lassen, ohne den Dienst zu stören:

```bash
cd /opt/DA.Eisbaden.TempCollector && sudo /usr/share/aspnet8.0/dotnet DA.Eisbaden.TempCollector.dll --once --dry-run
```

### Update einer bestehenden Installation
1. **Schemaänderungen zuerst:** neue Skripte unter `etc/sql/` gegen die produktive Datenbank ausführen, siehe [Datenbank](#datenbank). Neuer Code ohne passendes Schema bricht ab, z. B. mit *„Unknown column …“*.
2. Bauen (Schritt 2) und kopieren (Schritt 4).
3. Dienste neu starten:
   ```bash
   sudo systemctl restart DA.Eisbaden.WebAPI.service DA.Eisbaden.TempCollector.service
   ```
4. Hat sich `eisbaden.html` geändert, die Datei erneut in den Web-Root kopieren. Haben sich die Units unter `etc/systemd/system/` geändert, sie kopieren und `sudo systemctl daemon-reload` ausführen.
5. Prüfen (Schritt 7).

Die Dateien unter `etc/` werden per `.gitattributes` immer mit LF ausgecheckt. So funktionieren sie unter Linux auch dann, wenn sie von Windows aus kopiert wurden.

## Konventionen
- Kommentare und Log-Meldungen auf Deutsch, Code-Bezeichner auf Englisch
- Jede Klasse trägt einen `<ChangeLog>`-Kommentar (`<Create .../>`, `<Change ...>was</Change>`)
- Geheimnisse nur in `appsettings.local.json`, niemals in eingecheckten Dateien

## Offene Punkte / bekannte Einschränkungen
- **Schreibende Endpunkte sind nicht geschützt.** POST/PUT/DELETE gehen ohne Anmeldung. Bis es Credentials gibt, sollte nginx von außen nur `GET`/`OPTIONS` durchlassen (`limit_except GET OPTIONS { deny all; }`).
- Für Bilder gibt es noch keine eigenen Endpunkte, sie kommen nur über `GET api/WaterBody/{id}` (je Bild ~1 MB Base64).
- Keine EF-Migrations (siehe [Datenbank](#datenbank)).
- Die Werte von wassertemperatur.site sind Schätzungen der Seite, keine eigenen Messungen, erfahrungsgemäß sind die Werte aber durchaus realistisch.
