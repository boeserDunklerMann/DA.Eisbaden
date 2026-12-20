# Chat: XAML-UI zur Neuerfassung und Bearbeitung von Gewässern

Datum: 20.12.2026

---

## Anfrage

> erzeuge mir eine Xaml-UI, und zwar NUR das Xaml, zur Neuerfassung und Bearbeitung von Seen, im ähnlichen Design wie die Übersicht. Dabei sollen alle Bilder angezeigt werden, Löschen und Hinzufügen muss möglich sein. Die Temperaturen sollen in einer Readonly-Liste dargestellt werden. Das ViewModel usw. mache ich selbst

## Vorgehen

- Gelesen: `Views/OverviewPage.xaml` (+ Code-Behind), `App.xaml`, `MainWindow.xaml`, die Domain-Klassen (`WaterBody`, `WaterBodyImage`, `TemperatureEntry`, `TemperatureSource`, `DomainBase`), `OverviewViewModel`, `WaterBodyRow` und `Converters/ByteArrayToImageSourceConverter.cs`.
- Erstellt: `Views/WaterBodyEditPage.xaml` (nur XAML, kein Code-Behind, kein ViewModel).
- Geprüft: `dotnet build` des WPF-Projekts – 0 Warnungen, 0 Fehler. Die Seite wurde nicht gestartet, da das ViewModel noch fehlt.

## Antwort

Ich habe die Seite `Views/WaterBodyEditPage.xaml` erstellt. Sie ist reines XAML, ohne Code-Behind und ohne ViewModel. Das WPF-Projekt baut damit fehlerfrei (0 Warnungen, 0 Fehler). Gestartet und angesehen habe ich die Seite nicht, weil es das ViewModel noch nicht gibt.

**Aufbau, im Design der Übersicht** (gleiche Farben, gleicher Hintergrund, gleiche Schrift und Symbole):
- **Kopfbereich:** Zurück-Button, Titel „Neues Gewässer“ bzw. „Gewässer bearbeiten“, rechts die Buttons „Abbrechen“ (Esc) und „Speichern“ (Enter).
- **Linke Spalte, Stammdaten:** Felder für Name, Breiten- und Längengrad sowie die URL für die Temperaturabfrage. Fehler aus der Validierung erscheinen als roter Rahmen mit Text unter dem Feld.
- **Linke Spalte, Temperaturen:** reine Lese-Liste mit Messzeitpunkt, Quelle („Auto“ oder „Manuell“) und Wert in °C. Die Liste scrollt bis zu einer festen Höhe und rendert nur die sichtbaren Zeilen, sodass sie auch bei vielen Messwerten flüssig bleibt. Ohne Werte zeigt sie einen Hinweis.
- **Rechte Spalte, Bilder:** alle Bilder als Kacheln. Fährt man mit der Maus über eine Kachel oder springt per Tab hinein, erscheint ein roter Löschen-Button. Das erste Bild trägt das Schild „Titelbild“, weil die Übersicht es als Titelbild nimmt. Oben gibt es „Bild hinzufügen“; ohne Bilder ist die ganze Fläche ein Button zum Hinzufügen.
- **Fehlerleiste und Ladeanzeige** funktionieren wie in der Übersicht.

**Bindings, die das ViewModel bereitstellen muss** (stehen auch als Kommentar oben in der Datei):

| Binding | Typ / Hinweis |
|---|---|
| `IsNew` | `bool` |
| `Name`, `Latitude`, `Longitude`, `TempLookupUrl` | zum Bearbeiten (TwoWay); Validierung z. B. über `ObservableValidator` |
| `Images` | `ObservableCollection<…>`, jedes Element mit einer Property `Image` (`byte[]`), z. B. direkt `WaterBodyImage` |
| `TemperatureEntries` | Elemente mit `MeasureDate`, `TempInCelsius`, `Source`, z. B. direkt `TemperatureEntry` |
| `IsBusy`, `HasError`, `ErrorMessage` | wie in der Übersicht |
| `SaveCommand`, `CancelCommand`, `AddImageCommand` | |
| `RemoveImageCommand` | bekommt das zu löschende Bild-Element als Parameter |

**Was du noch wissen solltest:**
- Im Kopf der Seite verweist `d:DataContext` auf `vm:WaterBodyEditViewModel`. Diesen Namen habe ich angenommen; benennst du die Klasse anders, passt du ihn dort an. Er wirkt nur im Designer.
- Die Seite hat `Language="de-DE"`. Koordinaten gibt man deshalb mit Komma ein, und Zahlen werden deutsch angezeigt.
- `MeasureDate` wird unverändert angezeigt, und die Datenbank speichert in UTC. Für Ortszeit müsste das ViewModel die Werte vorher umrechnen (`ToLocalTime()`).
- Der Code-Behind fehlt noch: ein Konstruktor, der `InitializeComponent()` aufruft und den DataContext setzt, analog zu `OverviewPage.xaml.cs`.

---

## Anfrage

> speicher diesen Chat als WaterBodyEdit.md

## Antwort

Chat als `WaterBodyEdit.md` gespeichert. Der XAML-Code selbst steht nicht hier, sondern in `Views/WaterBodyEditPage.xaml`.
