\# Filmbewertung



Eine ASP.NET Core MVC-Webanwendung zur Bewertung

von Filmen und zur Auswertung abgegebener Stimmen.



\## Projektbeschreibung



Dieses Projekt entstand im Rahmen meiner Umschulung

zum Fachinformatiker für Anwendungsentwicklung.



Die Anwendung ermöglicht es Benutzern, einen Film

auszuwählen, eine Bewertung abzugeben und die

Abstimmungsergebnisse anzuzeigen.



Alle Bewertungen werden dauerhaft in einer

SQL-Server-Datenbank gespeichert.



\## Funktionen



\- Anzeige verfügbarer Filme aus der Datenbank

\- Auswahl eines Films über eine Dropdown-Liste

\- Bewertung anhand von sechs Bewertungsstufen

\- Speicherung abgegebener Stimmen

\- Gruppierung und Auswertung der Bewertungen

\- Anzeige der Stimmenanzahl pro Bewertung

\- Automatische Erstellung der Datenbank

\- Automatische Bereitstellung von Beispieldaten

\- Dauerhafte Speicherung der Abstimmungsergebnisse



\## Verwendete Technologien



| Technologie | Einsatzbereich |

|---|---|

| C# | Programmiersprache |

| .NET 10 | Entwicklungsplattform |

| ASP.NET Core MVC | Webentwicklung |

| Razor | Dynamische HTML-Ansichten |

| HTML5 | Benutzeroberfläche |

| CSS | Gestaltung der Benutzeroberfläche |

| Entity Framework Core | Datenbankzugriff (ORM) |

| SQL Server LocalDB | Datenspeicherung |

| LINQ | Datenabfragen und Gruppierung |

| Dependency Injection | Verwaltung von Abhängigkeiten |

| Git und GitHub | Versionsverwaltung |



\## Projektstruktur



\- `Controllers` – Verarbeitung von HTTP-Anfragen

\- `Models` – Datenmodelle und Datenbankkontext

\- `Views` – Darstellung der Benutzeroberfläche

\- `wwwroot` – Statische Dateien

\- `Program.cs` – Konfiguration und Anwendungsstart

\- `appsettings.json` – Anwendungskonfiguration



\## Datenbank



Die Anwendung verwendet eine lokale SQL-Server-Datenbank

mit dem Namen `PortfolioFilmbewertung`.



Die Datenbank besteht aus zwei Tabellen:



\- `Film`

\- `FilmAbstimmung`



Zwischen den Tabellen besteht eine 1:n-Beziehung.

Ein Film kann mehrere Bewertungen besitzen.



Beim ersten Programmstart wird die Datenbank mithilfe

von Entity Framework Core automatisch erstellt.

Bei einer leeren Filmtabelle werden sechs Beispielfilme

hinzugefügt (Seed Data).



\## Voraussetzungen



\- .NET 10 SDK

\- Microsoft SQL Server LocalDB

\- Optional: Visual Studio



\## Installation und Ausführung



Repository klonen:



```bash

git clone https://github.com/MazenHasako/Portfolio.git

```



In das Projektverzeichnis wechseln:



```bash

cd Portfolio/Filmbewertung/Filmbewertung

```



Abhängigkeiten wiederherstellen:



```bash

dotnet restore

```



Projekt kompilieren:



```bash

dotnet build

```



Anwendung starten:



```bash

dotnet run

```



Anschließend die im Terminal angezeigte lokale

URL im Browser öffnen.



Bei Bedarf kann der Connection String in der Datei

`appsettings.json` angepasst werden.



\## Lernziele



\- Verständnis der MVC-Architektur

\- Verarbeitung von HTTP-GET- und POST-Anfragen

\- Datenbankanbindung mit Entity Framework Core

\- Umsetzung relationaler Datenbankbeziehungen

\- Verwendung von LINQ, GroupBy und Count

\- Einsatz von Dependency Injection

\- Automatische Datenbankinitialisierung

\- Verarbeitung von Benutzereingaben

\- Versionsverwaltung mit Git und GitHub



\## Projektstatus



\- Datenbankverbindung erfolgreich getestet

\- Automatische Datenbankerstellung getestet

\- Bereitstellung der Beispieldaten getestet

\- Abstimmungsfunktion erfolgreich getestet

\- Gruppierung und Auswertung erfolgreich getestet

\- Dauerhafte Datenspeicherung erfolgreich getestet

\- Build ohne Fehler und Warnungen



Dieses Projekt dient zu Lern- und Demonstrationszwecken.

Weitere Verbesserungen der Benutzeroberfläche,

Eingabevalidierung und Sicherheit sind möglich.



\## Autor



\*\*Mazen Hasako\*\*



Angehender Fachinformatiker für Anwendungsentwicklung

