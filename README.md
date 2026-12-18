# DA.Eisbaden
Übersicht aktueller und historischer Wassertemperaturen ausgewählter Badeseen
## Rahmenbedingungen
- .Net 8, damit das auf äteren Raspberry PIs läuft

## fachliche Komponenten
- Datenbank: mariaDB, EF-generiert
- WebAPI: öffentliche Getter, Setter mit Credentials
- Web-Frontend: mit Gewässerauswahl und dashboard-ähnlicher Übersicht

## technische Komponenten
Zur sauberen Trennung und Testbarkeit, trennen wir das System in mehrere kleinere Einzelkomponente auf.

### DA.Eisbaden.Abstractions
Enthält Interfaces
### DA.Eisbaden.Core
Enthält das Domainmodel
### DA.Eisbaden.Infrastructure
Enthält Komponente zum Datenzugriff