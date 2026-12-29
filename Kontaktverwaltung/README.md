# Kontaktverwaltung

Eine C#-Konsolenanwendung zur Verwaltung von Kontakten
mit Entity Framework Core, Microsoft SQL Server und
Anbindung einer externen REST-API.

## Projektbeschreibung

Dieses Projekt entstand im Rahmen meiner Umschulung
zum Fachinformatiker für Anwendungsentwicklung.

Die Anwendung ermöglicht das Erstellen, Anzeigen,
Bearbeiten und Löschen von Kontakten. Die Daten werden
dauerhaft in einer SQL-Server-Datenbank gespeichert.

## Funktionen

- Neue Kontakte erstellen
- Gespeicherte Kontakte anzeigen
- Bestehende Kontakte bearbeiten
- Kontakte löschen
- Automatische Ortsermittlung anhand der Postleitzahl
- Manuelle Ortseingabe bei fehlgeschlagener PLZ-Abfrage
- Validierung von E-Mail-Adressen mittels Regex
- Validierung von Benutzereingaben
- Fehlerbehandlung bei der PLZ-Abfrage beim Erstellen
- Benutzerfreundliche Menüführung

## Verwendete Technologien

| Technologie | Einsatzbereich |
|---|---|
| C# | Programmiersprache |
| .NET 10 | Entwicklungsplattform |
| Entity Framework Core | Datenbankzugriff (ORM) |
| Microsoft SQL Server | Datenspeicherung |
| LINQ | Datenabfragen und Sortierung |
| REST-API | Automatische Ortsermittlung |
| JSON | Verarbeitung von API-Daten |
| Regex | Eingabevalidierung |
| Git und GitHub | Versionsverwaltung |

## Datenbank

Die Anwendung verwendet eine SQL-Server-Datenbank
mit dem Namen `PortfolioKontakte`.

Die Datenbank wird beim ersten Programmstart
automatisch erstellt, sofern der SQL Server
erreichbar ist und die erforderlichen Berechtigungen
vorhanden sind.

## REST-API

Für die automatische Ortsermittlung wird die
öffentliche Zippopotam.us-API verwendet.

https://api.zippopotam.us

Für die automatische PLZ-Abfrage ist eine
Internetverbindung erforderlich.

## Voraussetzungen

- .NET 10 SDK
- Microsoft SQL Server
- Internetverbindung für die automatische PLZ-Abfrage

## Installation und Ausführung

Repository klonen:

```bash
git clone https://github.com/MazenHasako/Portfolio.git
```

In das Projektverzeichnis wechseln:

```bash
cd Portfolio/Kontaktverwaltung
```

Bei Bedarf den Connection String in `Program.cs`
an die eigene SQL-Server-Instanz anpassen.

Abhängigkeiten wiederherstellen:

```bash
dotnet restore
```

Projekt kompilieren und starten:

```bash
dotnet build
dotnet run
```

## Lernziele

- Objektorientierte Programmierung (OOP)
- Umsetzung von CRUD-Operationen
- Datenbankanbindung mit Entity Framework Core
- Integration externer REST-APIs
- JSON-Deserialisierung
- Eingabevalidierung und Fehlerbehandlung
- Umgang mit Nullable Reference Types
- Versionsverwaltung mit Git und GitHub

## Projektstatus

- Alle vier CRUD-Operationen erfolgreich getestet
- Menüführung erfolgreich getestet
- Build ohne Fehler und Warnungen
- Weitere Verbesserungen der Fehlerbehandlung möglich

## Autor

**Mazen Hasako**

Angehender Fachinformatiker für Anwendungsentwicklung
