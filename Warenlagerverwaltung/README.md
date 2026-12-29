\# Warenlagerverwaltung mit Entity Framework Core



Eine C#-Konsolenanwendung zur Verwaltung und Auswertung von Artikeldaten in einer relationalen Datenbank.



Das Projekt entstand im Rahmen meiner Umschulung zum Fachinformatiker für Anwendungsentwicklung.



\## Funktionen



\- Import von Artikeldaten aus einer CSV-Datei

\- Automatische Erstellung der SQL-Server-Datenbank

\- Speicherung von Artikeldaten mit Entity Framework Core

\- Übernahme vorhandener Artikelnummern

\- Vermeidung eines erneuten Imports bei vorhandenen Daten

\- Berechnung des gesamten Warenwerts

\- Methoden zur Berechnung des Meldebestands und Bestellvorschlags



\## Verwendete Technologien



\- C#

\- .NET 10

\- Entity Framework Core

\- Microsoft SQL Server

\- LINQ

\- CSV-Dateiverarbeitung



\## Projektstruktur



| Datei | Beschreibung |

| --- | --- |

| Artikel.cs | Datenmodell und Berechnungsmethoden |

| ArtikelContext.cs | Datenbankverbindung und Datenimport |

| Program.cs | Einstiegspunkt der Anwendung |

| Artikel.csv | Beispieldaten |

| WarenlagerEF.csproj | Projektkonfiguration |



\## Voraussetzungen



\- .NET 10 SDK

\- Microsoft SQL Server

\- Windows-Authentifizierung

\- Berechtigung zur Erstellung einer Datenbank



Die lokale SQL-Server-Verbindung kann bei Bedarf in ArtikelContext.cs angepasst werden.



\## Anwendung starten



```bash

dotnet restore

dotnet build

dotnet run

```



\## Beispielausgabe



```text

Warenwert: 28472,50 €

```



\## Lernziele und erworbene Kenntnisse



\- Objektorientierte Programmierung

\- Relationale Datenbanken

\- Entity Framework Core und DbContext

\- Verarbeitung externer Datenquellen

\- Datenbankabfragen mit LINQ

\- Fehleranalyse und Fehlerbehebung



\## Mögliche Weiterentwicklungen



\- Benutzeroberfläche mit WPF oder ASP.NET Core

\- Hinzufügen, Bearbeiten und Löschen von Artikeln

\- Automatisierte Softwaretests

\- Verbesserte Eingabevalidierung

\- Kulturunabhängiger CSV-Import

\- Verwendung von decimal für Geldbeträge



\## Autor



Mazen Hasako



Angehender Fachinformatiker für Anwendungsentwicklung



