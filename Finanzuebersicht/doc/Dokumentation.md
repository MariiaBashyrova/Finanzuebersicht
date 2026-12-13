<!--
Dokumentation_v1.1.md
Projekt: Finanzübersicht
Autorin: Mariia Bashyrova
-->

<div align="center">

# Finanzübersicht

## Webanwendung zur Verwaltung persönlicher Finanzen

<br>

**Projektdokumentation**

<br><br>

**Autorin:** Mariia Bashyrova  
**Bildungseinrichtung:** Lutz + Grub Academy GmbH  
**Umschulung:** Fachinformatikerin für Anwendungsentwicklung  
**Gruppe:** U FI 25-4  
**Projekt:** Projektwoche Webprogrammierung  
**Abgabedatum:** 14.12.2026

</div>

---

# Inhaltsverzeichnis

1. [Projektübersicht](#1-projektübersicht)
2. [Anforderungen und fachliche Grundlagen](#2-anforderungen-und-fachliche-grundlagen)
3. [Technische Architektur und verwendete Technologien](#3-technische-architektur-und-verwendete-technologien)
4. [Anwendungsstruktur und UML-Diagramme](#4-anwendungsstruktur-und-uml-diagramme)
5. [Datenmodell und Datenbank](#5-datenmodell-und-datenbank)
6. [Implementierung](#6-implementierung)
7. [Benutzeroberfläche](#7-benutzeroberfläche)
8. [Tests](#8-tests)
9. [Fazit und Ausblick](#9-fazit-und-ausblick)

---

# 1. Projektübersicht

## 1.1 Projektbeschreibung

**Finanzübersicht** ist eine webbasierte Anwendung zur Verwaltung und Auswertung persönlicher Finanzen.

Das Ziel des Projekts ist die Entwicklung einer Anwendung, mit der registrierte Benutzer ihre persönlichen Finanzdaten zentral verwalten können. Dazu gehören die Verwaltung mehrerer Finanzkonten, die Erfassung von Einnahmen und Ausgaben sowie die Durchführung von Überweisungen zwischen eigenen Konten.

Die Anwendung ermöglicht außerdem die Auswertung der finanziellen Aktivitäten innerhalb ausgewählter Zeiträume. Durch Filter und grafische Darstellungen erhalten Benutzer einen Überblick über ihre Einnahmen, Ausgaben und Kontostände.

Die Anwendung wurde im Rahmen der Projektwoche Webprogrammierung entwickelt.

## 1.2 Zielsetzung

Das Hauptziel besteht darin, eine funktionsfähige Webanwendung zu entwickeln, die grundlegende Aufgaben der persönlichen Finanzverwaltung abbildet.

Die Anwendung verfolgt insbesondere folgende Ziele:

- Verwaltung mehrerer Finanzkonten
- Erfassung, Bearbeitung und Löschung von Einnahmen und Ausgaben
- Verwaltung von Einnahmen- und Ausgabenkategorien
- Durchführung von Überweisungen zwischen eigenen Konten
- Berechnung der aktuellen Kontostände unter Berücksichtigung der Buchungen und Überweisungen
- Filterung finanzieller Daten nach Zeitraum, Konten und Kategorien
- Grafische und tabellarische Auswertung der Finanzdaten
- Registrierung, Anmeldung und Abmeldung von Benutzern
- Trennung der Finanzdaten unterschiedlicher Benutzer

## 1.3 Zielgruppe

Die Anwendung richtet sich an Privatpersonen, die ihre persönlichen Finanzen eigenständig organisieren und ihre finanzielle Situation besser nachvollziehen möchten.

Sie eignet sich insbesondere für Benutzer, die mehrere Konten verwalten und ihre Einnahmen und Ausgaben regelmäßig erfassen und analysieren möchten.

## 1.4 Funktionsumfang

Die Anwendung umfasst folgende Hauptbereiche:

| Bereich | Beschreibung |
|---|---|
| Dashboard | Übersicht über den Finanzstatus, die Konten und die letzten Buchungen |
| Konten | Anlegen, Bearbeiten und Löschen von Finanzkonten sowie Anzeige der aktuellen Kontostände |
| Kategorien | Verwaltung von Kategorien für Einnahmen und Ausgaben |
| Buchungen | Erfassen, Bearbeiten und Löschen von Einnahmen und Ausgaben |
| Überweisungen | Erfassen und Verwalten von Geldtransfers zwischen eigenen Konten |
| Auswertungen | Grafische und tabellarische Analyse der Finanzdaten |
| Benutzerverwaltung | Registrierung, Anmeldung und Abmeldung |

Bei der Berechnung eines Kontostands werden Einnahmen und Ausgaben sowie eingehende und ausgehende Überweisungen berücksichtigt. Überweisungen zwischen eigenen Konten gelten nicht als Einnahmen oder Ausgaben, da sie lediglich eine Verschiebung von Geld zwischen den eigenen Konten darstellen.

---

# 2. Anforderungen und fachliche Grundlagen

## 2.1 Funktionale Anforderungen

Die funktionalen Anforderungen beschreiben, welche Aufgaben die Anwendung aus Sicht der Benutzer erfüllen soll.

### 2.1.1 Benutzerverwaltung

- Benutzer können sich mit einer E-Mail-Adresse und einem Passwort registrieren.
- Registrierte Benutzer können sich anmelden und abmelden.
- Jeder Benutzer arbeitet ausschließlich mit seinen eigenen Finanzdaten.
- Die Authentifizierung wird mit ASP.NET Core Identity umgesetzt.

### 2.1.2 Kontenverwaltung

- Benutzer können mehrere Konten anlegen.
- Für jedes Konto werden eine Bezeichnung und ein Anfangssaldo gespeichert.
- Konten können bearbeitet und gelöscht werden.
- Der aktuelle Kontostand wird anhand des Anfangssaldos, der zugehörigen Buchungen und der Überweisungen berechnet.

### 2.1.3 Kategorienverwaltung

- Benutzer können Kategorien für Einnahmen und Ausgaben anlegen.
- Kategorien können bearbeitet und gelöscht werden.
- Eine Buchung wird einer passenden Kategorie zugeordnet.
- Einnahmen- und Ausgabenkategorien werden getrennt verwaltet.

### 2.1.4 Buchungsverwaltung

- Benutzer können Einnahmen und Ausgaben erfassen.
- Eine Buchung enthält insbesondere Datum, Betrag, Beschreibung, Konto und Kategorie.
- Bestehende Buchungen können bearbeitet und gelöscht werden.
- Buchungen werden entsprechend ihrem Typ als Einnahme oder Ausgabe behandelt.
- Die Buchungsübersicht kann nach Zeitraum, Konten und Kategorien gefiltert werden.

### 2.1.5 Überweisungen

- Benutzer können Geldbeträge zwischen ihren eigenen Konten übertragen.
- Eine Überweisung enthält Quellkonto, Zielkonto, Betrag, Datum und optional eine Beschreibung.
- Überweisungen können bearbeitet und gelöscht werden.
- Überweisungen beeinflussen die Kontostände der beteiligten Konten.
- Überweisungen werden nicht als Einnahmen oder Ausgaben in den entsprechenden Auswertungen gezählt.

### 2.1.6 Finanzielle Auswertungen

- Einnahmen und Ausgaben können nach Kategorien ausgewertet werden.
- Kategorienbezogene Anteile können als Kreisdiagramm dargestellt werden.
- Finanzielle Entwicklungen können in Verlaufsdiagrammen dargestellt werden.
- Die Entwicklung der Kontostände kann für einen ausgewählten Zeitraum angezeigt werden.
- Eine tabellarische Kategorienübersicht ermöglicht den Wechsel zur Buchungsübersicht mit den entsprechenden Filtern.

### 2.1.7 Filterfunktionen

Die Finanzdaten können anhand folgender Kriterien eingeschränkt werden:

- Zeitraum: Woche, Monat, Jahr oder frei definierter Zeitraum
- ausgewählte Konten
- ausgewählte Kategorien

Die Filter werden in den entsprechenden Übersichten und Auswertungen verwendet. Bei einem Wechsel zwischen den Auswertungsansichten bleiben die ausgewählten Filter erhalten.

In der Buchungsübersicht werden die Buchungen innerhalb des ausgewählten Zeitraums zusätzlich nach Tagen gruppiert. Die tägliche Gruppierung dient der übersichtlichen Darstellung und stellt keine eigene Filteroption dar.

## 2.2 Fachliche Regeln

Für die korrekte Verarbeitung der Finanzdaten gelten folgende Regeln:

**Regel 1 – Trennung von Einnahmen und Ausgaben**  
Eine Buchung wird als Einnahme oder Ausgabe erfasst. Der Buchungstyp bestimmt, wie sich der Betrag auf den Kontostand auswirkt.

**Regel 2 – Berechnung des Kontostands**  
Der aktuelle Kontostand ergibt sich aus dem Anfangssaldo, zuzüglich der Einnahmen und eingehenden Überweisungen sowie abzüglich der Ausgaben und ausgehenden Überweisungen.

**Regel 3 – Behandlung von Überweisungen**  
Eine Überweisung verändert den Kontostand des Quellkontos und des Zielkontos. Sie stellt jedoch weder eine Einnahme noch eine Ausgabe dar und wird deshalb nicht in die Einnahmen- und Ausgabenstatistik eingerechnet.

**Regel 4 – Benutzerbezogene Daten**  
Konten, Kategorien, Buchungen und Überweisungen sind einem Benutzer zugeordnet. Ein Benutzer darf nur auf seine eigenen Finanzdaten zugreifen.

**Regel 5 – Zuordnung von Buchungen**  
Jede Buchung wird einem Konto und einer passenden Kategorie zugeordnet.

## 2.3 Nichtfunktionale Anforderungen

Neben den fachlichen Funktionen wurden folgende Qualitätsanforderungen berücksichtigt:

- **Benutzerfreundlichkeit:** Die Oberfläche soll übersichtlich und verständlich aufgebaut sein.
- **Sicherheit:** Die Authentifizierung erfolgt über ASP.NET Core Identity. Passwörter werden nicht im Klartext gespeichert.
- **Datentrennung:** Finanzdaten verschiedener Benutzer müssen voneinander getrennt bleiben.
- **Wartbarkeit:** Die Anwendung ist in Controller, Models, ViewModels, Services und Views aufgeteilt.
- **Konsistente Kontostände:** Änderungen oder Löschungen von Buchungen und Überweisungen müssen bei der Berechnung der aktuellen Kontostände korrekt berücksichtigt werden.
- **Responsive Darstellung:** Die Benutzeroberfläche soll auch auf kleineren Bildschirmen verwendbar sein.

## 2.4 Projektabgrenzung

Nicht Bestandteil des Projekts sind:

- Budgetplanung
- Währungsumrechnung und Verwaltung mehrerer Währungen
- direkte Anbindung an Bankkonten
- automatischer Import von Kontoauszügen
- Zwei-Faktor-Authentifizierung

Der Schwerpunkt liegt auf der manuellen Verwaltung persönlicher Konten und Buchungen, der korrekten Berechnung der Kontostände sowie der Auswertung der erfassten Finanzdaten.



# 3. Technische Architektur und verwendete Technologien

## 3.1 Architekturüberblick

Die Anwendung **Finanzübersicht** basiert auf ASP.NET Core MVC und folgt einer serverseitig orientierten Client-Server-Architektur.

Die Verarbeitung der Anfragen, die Geschäftslogik und der Zugriff auf die Datenbank erfolgen überwiegend auf dem Server. Die Ergebnisse werden mit Razor Views als HTML-Seiten an den Browser zurückgegeben.

JavaScript wird ergänzend für interaktive Elemente der Benutzeroberfläche und für die Darstellung der Diagramme eingesetzt.

Die Anwendung ist in mehrere Bereiche gegliedert:

- **Controllers:** Entgegennahme und Verarbeitung der HTTP-Anfragen sowie Auswahl der passenden Ansichten
- **Models:** Abbildung der fachlichen Datenobjekte
- **ViewModels:** Bereitstellung und Aufbereitung der Daten für die Ansichten
- **Services:** Kapselung wiederverwendbarer Anwendungslogik
- **Views:** Darstellung der Benutzeroberfläche mit Razor
- **Daten:** Konfiguration des Entity Framework Core Datenbankkontexts
- **Areas/Identity:** Seiten für Registrierung, Anmeldung und Abmeldung

Diese Aufteilung unterstützt die Trennung zwischen Datenhaltung, Anwendungslogik und Darstellung.

## 3.2 Verwendete Technologien

| Technologie | Einsatz im Projekt |
|---|---|
| C# | Programmiersprache für die serverseitige Anwendungslogik |
| .NET 9 | Laufzeit- und Entwicklungsplattform |
| ASP.NET Core MVC | Webframework für Routing, Controller und Views |
| Razor Views | Serverseitige Erzeugung der HTML-Seiten |
| HTML5 | Struktur der Webseiten |
| CSS | Gestaltung und Layout der Benutzeroberfläche |
| JavaScript | Interaktive Funktionen und Diagrammsteuerung |
| Bootstrap | Grundlegende Layout- und UI-Komponenten |
| Bootstrap Icons | Symbole in der Benutzeroberfläche |
| Chart.js | Darstellung der Finanzdiagramme |
| Entity Framework Core | Objekt-relationaler Datenzugriff |
| SQLite | Relationale Datenbank |
| ASP.NET Core Identity | Registrierung und Authentifizierung der Benutzer |

## 3.3 Serverseitiges Rendering (SSR)

Für die Anwendung wurde serverseitiges Rendering (Server-Side Rendering, SSR) gewählt.

Bei diesem Ansatz verarbeitet der Server eine Anfrage und erzeugt mithilfe von Razor Views eine vollständige HTML-Seite. Der Browser erhält das fertige HTML-Dokument und stellt es dar.

Die wesentlichen Schritte sind:

1. Der Benutzer ruft eine Seite auf oder sendet ein Formular ab.
2. ASP.NET Core leitet die Anfrage anhand des Routings an den zuständigen Controller weiter.
3. Der Controller verarbeitet die Anfrage und greift bei Bedarf auf Services und den Datenbankkontext zu.
4. Die benötigten Daten werden an eine Razor View übergeben.
5. Die Razor View erzeugt das HTML-Ergebnis, das an den Browser gesendet wird.

SSR ist für dieses Projekt geeignet, da die Anwendung überwiegend aus Formularen, Listen, Filtern und serverseitig berechneten Auswertungen besteht. Eine separate clientseitige Anwendungsarchitektur ist für den vorgesehenen Funktionsumfang nicht erforderlich.

JavaScript ergänzt die serverseitige Darstellung dort, wo eine unmittelbare Interaktion im Browser sinnvoll ist, beispielsweise bei Filterdialogen und Diagrammen.

## 3.4 Backend und MVC-Struktur

Das Backend wurde mit ASP.NET Core MVC und C# umgesetzt.

Die Controller übernehmen die Verarbeitung der Anfragen und koordinieren die Zusammenarbeit zwischen Datenmodell, Services und Ansichten.

Folgende Controller sind implementiert:

| Controller | Zuständigkeit |
|---|---|
| `HomeController` | Anzeige des Dashboards |
| `KontoController` | Verwaltung der Konten |
| `KategorieController` | Verwaltung der Einnahmen- und Ausgabenkategorien |
| `BuchungController` | Verwaltung und Filterung der Einnahmen und Ausgaben |
| `UeberweisungController` | Verwaltung der Überweisungen |
| `AuswertungController` | Berechnung und Anzeige der finanziellen Auswertungen |

Die Controller verwenden ViewModels, um die für die jeweilige Ansicht benötigten Daten bereitzustellen. Dadurch müssen Ansichten nicht direkt die gesamte Datenstruktur der Anwendung verarbeiten.

## 3.5 Services und Dependency Injection

Wiederverwendbare Anwendungslogik ist in Services ausgelagert. Die Services werden über Dependency Injection in die benötigten Controller eingebunden.

Im Projekt sind insbesondere folgende Services vorhanden:

**KontoService**

Der `KontoService` berechnet die aktuellen Kontostände. Dabei berücksichtigt er:

- den Anfangssaldo des Kontos,
- Einnahmen,
- Ausgaben,
- eingehende Überweisungen,
- ausgehende Überweisungen.

Die Berechnung kann optional zu einem bestimmten Stichtag erfolgen.

**ZeitraumService**

Der `ZeitraumService` ermittelt den Start- und Endzeitpunkt eines ausgewählten Zeitraums. Unterstützt werden Tag, Woche, Monat, Jahr und ein frei definierter Zeitraum. Der Service wird von den Ansichten und Auswertungen verwendet, die eine zeitliche Filterung benötigen.

Beide Services werden in `Program.cs` mit einer Scoped-Lebensdauer registriert. Dadurch steht innerhalb einer HTTP-Anfrage jeweils eine passende Serviceinstanz zur Verfügung.

## 3.6 Datenzugriff und Datenbank

Für die Datenhaltung wird SQLite verwendet. Der Zugriff auf die Datenbank erfolgt mit Entity Framework Core.

Der zentrale Datenbankkontext heißt `FinanzDbContext` und befindet sich im Namespace `Finanzuebersicht.Daten`. Er erbt von `IdentityDbContext<Benutzer>` und enthält neben den Identity-Datenbanktabellen die DbSets für:

- `Konten`
- `Kategorien`
- `Buchungen`
- `Ueberweisungen`

Die Datenbankverbindung wird über die Konfiguration in `appsettings.json` bereitgestellt. Der Datenbankkontext wird in `Program.cs` über Dependency Injection registriert.

Die Datenbank wird beim Start der Anwendung mit `Database.EnsureCreated()` angelegt, sofern sie noch nicht existiert.

Für Geldbeträge verwendet das Datenmodell den C#-Datentyp `decimal`. Im Datenbankkontext werden Geldwerte über einen Value Converter in ganzzahlige Cent-Beträge umgewandelt und beim Lesen wieder in Dezimalwerte zurückkonvertiert.

## 3.7 Benutzerverwaltung und Lokalisierung

Für die Registrierung und Authentifizierung wird ASP.NET Core Identity verwendet. Als benutzerspezifischer Identity-Typ dient die Klasse `Benutzer`, die von `IdentityUser` erbt.

Die Identity-Daten werden über den `FinanzDbContext` und Entity Framework Core gespeichert. Die Anmeldung und Autorisierung sind in die Middleware-Pipeline von ASP.NET Core eingebunden.

Die Anwendung ist auf die deutsche Sprache und Kultur eingestellt. In `Program.cs` wird `de-DE` als Standardkultur sowie als unterstützte Kultur für Formatierung und Benutzeroberfläche festgelegt. Dadurch werden unter anderem Datums- und Zahlenformate entsprechend der deutschen Konvention dargestellt.

## 3.8 Frontend und Diagramme

Die Benutzeroberfläche wird mit Razor Views, HTML und CSS umgesetzt. Bootstrap unterstützt das Layout und die Gestaltung der UI-Komponenten. Bootstrap Icons werden für Symbole und Aktionsschaltflächen verwendet.

JavaScript ergänzt die Benutzeroberfläche um interaktive Funktionen. Dazu gehören unter anderem die Bedienung von Filterelementen und die Aktualisierung der Auswertungsansichten.

Für die grafische Darstellung der Finanzdaten wird Chart.js eingesetzt. Die Diagramme werden im Browser auf Grundlage der vom Server bereitgestellten Daten erzeugt. Je nach Auswertungsansicht kommen Kreis-, Linien- oder Säulendiagramme zum Einsatz.



# 4. Anwendungsstruktur und UML-Diagramme

Dieses Kapitel beschreibt den strukturellen Aufbau der Anwendung und die wichtigsten fachlichen Zusammenhänge. Die UML-Diagramme wurden mit PlantUML erstellt und orientieren sich an der implementierten Projektstruktur.

## 4.1 UML-Klassendiagramm

Das Klassendiagramm zeigt die zentralen Entitäten des fachlichen Datenmodells sowie ihre Attribute und Beziehungen.

Die Klasse `Benutzer` erweitert `IdentityUser` und stellt den benutzerspezifischen Identity-Typ dar. Die Klassen `Konto`, `Kategorie`, `Buchung` und `Ueberweisung` bilden die fachlichen Daten der Finanzverwaltung ab.

Eine Buchung gehört jeweils zu genau einem Benutzer, einem Konto und einer Kategorie. Eine Überweisung gehört zu genau einem Benutzer und verweist auf ein Quellkonto sowie ein Zielkonto.

```plantuml
@startuml
hide methods
skinparam classAttributeIconSize 0

class Benutzer {
  .. erbt von IdentityUser ..
}

class Konto {
  +int Id
  +string Name
  +string? Bezeichnung
  +decimal Anfangsstand
  +string BenutzerId
  +decimal AktuellerKontostand <<NotMapped>>
}

class Kategorie {
  +int Id
  +string Name
  +Buchungstyp Typ
  +string BenutzerId
}

class Buchung {
  +int Id
  +decimal Betrag
  +DateTime Datum
  +string? Beschreibung
  +int KontoId
  +int KategorieId
  +string BenutzerId
}

class Ueberweisung {
  +int Id
  +decimal Betrag
  +DateTime Datum
  +string? Beschreibung
  +int QuellkontoId
  +int ZielkontoId
  +string BenutzerId
}

enum Buchungstyp {
  Einnahme
  Ausgabe
}

Benutzer "1" -- "0..*" Konto : besitzt
Benutzer "1" -- "0..*" Kategorie : besitzt
Benutzer "1" -- "0..*" Buchung : erfasst
Benutzer "1" -- "0..*" Ueberweisung : erfasst

Konto "1" -- "0..*" Buchung : enthält
Kategorie "1" -- "0..*" Buchung : klassifiziert

Konto "1" -- "0..*" Ueberweisung : Quellkonto
Konto "1" -- "0..*" Ueberweisung : Zielkonto

Kategorie --> Buchungstyp
Benutzer --|> IdentityUser
@enduml
```

Das Diagramm zeigt die Entitäten, ihre wesentlichen Attribute und die Kardinalitäten der Beziehungen. Der aktuelle Kontostand ist als `NotMapped` gekennzeichnet und wird zur Laufzeit berechnet.

## 4.2 UML-Sequenzdiagramm: Eine Buchung anlegen

Das Sequenzdiagramm zeigt den Ablauf beim Anlegen einer neuen Einnahme oder Ausgabe.

Der Benutzer öffnet zunächst das Buchungsformular. Der Controller stellt die Konten und die zum Buchungstyp passenden Kategorien bereit. Nach dem Absenden des Formulars werden die Eingaben und die Zuordnung zu den Daten des angemeldeten Benutzers geprüft. Nur bei gültigen Daten wird die Buchung gespeichert.

```plantuml
@startuml
actor Benutzer
boundary "Browser\n(Razor View)" as View
control "BuchungController" as Controller
database "FinanzDbContext" as Context
database "SQLite-Datenbank" as DB

Benutzer -> View : Neue Buchung öffnen
View -> Controller : GET Create(typ)
Controller -> Context : Konten und passende Kategorien\nfür Benutzer laden
Context -> DB : SELECT
DB --> Context : Konten und Kategorien
Context --> Controller : Daten
Controller --> View : Formular mit ViewModel anzeigen
View --> Benutzer : Buchungsformular

Benutzer -> View : Buchungsdaten eingeben\nund absenden
View -> Controller : POST Create(ViewModel)

Controller -> Context : Prüfen, ob Konto und Kategorie\nzum Benutzer und Buchungstyp gehören
Context -> DB : SELECT / EXISTS
DB --> Context : Prüfergebnis
Context --> Controller : Prüfergebnis

alt Eingaben ungültig
  Controller --> View : Formular mit Validierungsfehlern
  View --> Benutzer : Fehlermeldungen anzeigen
else Eingaben gültig
  Controller -> Context : Neue Buchung hinzufügen
  Controller -> Context : SaveChangesAsync()
  Context -> DB : INSERT Buchung
  DB --> Context : Speicherung erfolgreich
  Context --> Controller : Erfolg
  Controller --> View : Redirect zur Buchungsübersicht
  View --> Benutzer : Aktualisierte Buchungsübersicht
end
@enduml
```

Die serverseitige Validierung prüft die Benutzerzugehörigkeit von Konto und Kategorie sowie die Übereinstimmung des Kategorie- und Buchungstyps. Nur gültige Daten werden über Entity Framework Core gespeichert.

## 4.3 UML-Aktivitätsdiagramm: Eine Buchung anlegen

Das Aktivitätsdiagramm stellt denselben Vorgang aus Sicht des Prozessablaufs dar. Es zeigt insbesondere die Entscheidung, ob die eingegebenen Daten gültig sind.

```plantuml
@startuml
start

:Benutzer öffnet das Buchungsformular;
:Controller lädt Konten und passende Kategorien;
:Formular wird angezeigt;

:Benutzer gibt Buchungsdaten ein;
:Formular wird abgesendet;

:Server prüft die Eingaben;
:Konto und Kategorie werden\nauf Benutzerzugehörigkeit geprüft;
:Kategorie-Typ wird mit Buchungstyp verglichen;

if (Sind alle Daten gültig?) then (Ja)
  :Buchungsobjekt erstellen;
  :Buchung mit Entity Framework Core speichern;
  :Zur Buchungsübersicht weiterleiten;
  :Aktualisierte Buchungsübersicht anzeigen;
else (Nein)
  :Validierungsfehler hinzufügen;
  :Formular erneut anzeigen;
  :Benutzer korrigiert die Eingaben;
endif

stop
@enduml
```

Bei ungültigen Eingaben wird nicht gespeichert; das Formular wird mit Validierungsmeldungen erneut angezeigt.

## 4.4 Strukturdiagramm der Anwendung

Das folgende PlantUML-Diagramm zeigt die logische Anwendungsstruktur und die Zusammenarbeit der wichtigsten Komponenten.

```plantuml
@startuml
skinparam componentStyle rectangle

actor "Benutzer" as Nutzer

package "Client" {
  [Webbrowser] as Browser
}

package "ASP.NET Core MVC-Anwendung" {

  package "Presentation Layer" {
    [Razor Views] as Views
    [JavaScript / CSS / Bootstrap] as FrontendAssets
    [Chart.js] as ChartJS
  }

  package "Application Layer" {
    [HomeController] as HomeController
    [KontoController] as KontoController
    [KategorieController] as KategorieController
    [BuchungController] as BuchungController
    [UeberweisungController] as UeberweisungController
    [AuswertungController] as AuswertungController
    [Identity Razor Pages] as IdentityPages
  }

  package "Business Logic" {
    [KontoService] as KontoService
    [ZeitraumService] as ZeitraumService
  }

  package "Data Access" {
    [FinanzDbContext] as DbContext
    [Entity Framework Core] as EFCore
  }

  package "Domain Model" {
    [Benutzer] as BenutzerModel
    [Konto] as KontoModel
    [Kategorie] as KategorieModel
    [Buchung] as BuchungModel
    [Ueberweisung] as UeberweisungModel
    [ViewModels] as ViewModels
  }
}

database "SQLite-Datenbank" as SQLite

Nutzer --> Browser
Browser --> Views : HTTP-Anfrage / HTML-Antwort
Views --> FrontendAssets
Views --> ChartJS : Diagrammdaten

Views --> HomeController
Views --> KontoController
Views --> KategorieController
Views --> BuchungController
Views --> UeberweisungController
Views --> AuswertungController
Browser --> IdentityPages : Anmeldung / Registrierung

HomeController --> KontoService
AuswertungController --> KontoService
AuswertungController --> ZeitraumService

HomeController --> DbContext
KontoController --> DbContext
KategorieController --> DbContext
BuchungController --> DbContext
UeberweisungController --> DbContext
AuswertungController --> DbContext
IdentityPages --> DbContext

DbContext --> EFCore
EFCore --> SQLite
DbContext ..> BenutzerModel
DbContext ..> KontoModel
DbContext ..> KategorieModel
DbContext ..> BuchungModel
DbContext ..> UeberweisungModel
HomeController ..> ViewModels
AuswertungController ..> ViewModels
@enduml
```

Die Struktur gliedert sich in Präsentation, Controller, Services, Datenzugriff und Domänenmodell. Die Controller verarbeiten Anfragen, Razor Views erzeugen die Oberfläche und `FinanzDbContext` stellt den Zugriff auf SQLite bereit. Identity verwendet denselben Datenbankkontext.

---

# 5. Datenmodell und Datenbank

## 5.1 Datenmodell im Überblick

Das Datenmodell umfasst fünf zentrale Entitäten: `Benutzer`, `Konto`, `Kategorie`, `Buchung` und `Ueberweisung`. Ihre Attribute und Beziehungen sind bereits im UML-Klassendiagramm in Abschnitt 4.1 dargestellt. Daher werden die einzelnen Eigenschaften hier nicht nochmals tabellarisch aufgeführt.

Die Klasse `Benutzer` erweitert `IdentityUser`. Alle fachlichen Finanzdatensätze sind über `BenutzerId` einem Benutzer zugeordnet. Eine Buchung verbindet jeweils ein Konto mit einer Kategorie. Eine Überweisung verweist auf ein Quellkonto und ein Zielkonto.

## 5.2 Datenbank und Entity Framework Core

Die Anwendung verwendet SQLite als relationales Datenbanksystem und Entity Framework Core für den Datenzugriff. Der zentrale Kontext `FinanzDbContext` erbt von `IdentityDbContext<Benutzer>` und verwaltet sowohl die Identity-Daten als auch die fachlichen Entitäten. Dazu gehören die DbSets `Konten`, `Kategorien`, `Buchungen` und `Ueberweisungen`.

Beim Start wird `Database.EnsureCreated()` aufgerufen. Dadurch werden Datenbank und Schema angelegt, falls sie noch nicht existieren.

## 5.3 Datenintegrität und Geldbeträge

Die Beziehungen zwischen den Entitäten werden im `FinanzDbContext` mit der Fluent API konfiguriert. Für abhängige Datensätze ist `DeleteBehavior.Restrict` festgelegt. Zusätzliche Datenbankregeln stellen unter anderem erforderliche Namen, gültige Kategorietypen, positive Buchungs- und Überweisungsbeträge sowie unterschiedliche Quell- und Zielkonten sicher.

Geldbeträge werden in den C#-Modellen als `decimal` verarbeitet. Ein `ValueConverter<decimal, long>` speichert sie in SQLite als ganzzahlige Cent-Beträge und wandelt sie beim Lesen wieder in `decimal` um. Der Converter wird für `Konto.Anfangsstand`, `Buchung.Betrag` und `Ueberweisung.Betrag` verwendet.

# 6. Implementierung

Die in den vorherigen Kapiteln beschriebenen Komponenten bilden die Grundlage für die Umsetzung der Anwendungsfunktionen. Die Controller stellen die Funktionen zur Verwaltung von Konten, Kategorien, Buchungen und Überweisungen bereit.

Benutzer können Finanzdaten anlegen, bearbeiten und löschen. Die Kontostände werden aus dem Anfangssaldo sowie den zugehörigen Buchungen und Überweisungen berechnet. Überweisungen verändern dabei das Quell- und Zielkonto, werden aber nicht als Einnahmen oder Ausgaben gezählt.

Die wiederkehrende Berechnung der Kontostände und die Ermittlung von Zeiträumen sind in Services ausgelagert. Die für die Ansichten benötigten Daten werden über ViewModels bereitgestellt. Die technische Umsetzung mit MVC, Entity Framework Core und SQLite wurde bereits in Kapitel 3 beschrieben.

# 7. Benutzeroberfläche

Die Benutzeroberfläche ist in mehrere Bereiche gegliedert, die über die Hauptnavigation erreichbar sind. Das Dashboard bietet einen schnellen Überblick über die finanzielle Situation. Die weiteren Seiten dienen der Verwaltung von Konten, Kategorien, Buchungen und Überweisungen sowie der Analyse der Finanzdaten.

## 7.1 Dashboard

Das Dashboard zeigt das Gesamtguthaben aller Konten sowie die Einnahmen und Ausgaben des aktuellen Monats. Zusätzlich werden die vorhandenen Konten und die zuletzt erfassten Buchungen angezeigt.

<img src="images/01-dashboard.webp" alt="Dashboard der Finanzübersicht" width="850">

*Abbildung 1: Dashboard mit finanziellen Kennzahlen, Konten und letzten Buchungen.*

## 7.2 Konten und Kategorien

Auf der Kontenseite werden die angelegten Konten mit ihren aktuellen Kontoständen angezeigt. Konten können hinzugefügt, bearbeitet und gelöscht werden. Die Kategorienseite trennt Einnahmen- und Ausgabenkategorien, damit Buchungen eindeutig zugeordnet werden können.

<div>
<img src="images/02-konten.webp" alt="Kontenübersicht" width="420">
<img src="images/03-kategorien.webp" alt="Kategorienübersicht" width="420">
</div>

*Abbildung 2: Verwaltung der Konten und Kategorien.*

## 7.3 Buchungen

Die Buchungsübersicht stellt Einnahmen und Ausgaben getrennt dar. Die Buchungen werden nach Datum gruppiert. Über die Filter können Zeitraum, Konten und Kategorien ausgewählt werden. Neue Buchungen lassen sich direkt über die entsprechende Schaltfläche erfassen.

<img src="images/04-buchungen.webp" alt="Buchungsübersicht mit Filtern" width="650">

*Abbildung 3: Buchungsübersicht mit Zeitraum-, Konto- und Kategorienfiltern.*

## 7.4 Überweisungen

Die Überweisungsseite dient zum Verschieben von Geld zwischen den eigenen Konten. In der Übersicht werden Datum, Verwendungszweck, Quellkonto, Zielkonto und Betrag angezeigt.

<img src="images/05-ueberweisungen.webp" alt="Übersicht der Überweisungen" width="650">

*Abbildung 4: Übersicht der Überweisungen zwischen eigenen Konten.*

## 7.5 Auswertungen

Die Auswertungsseite stellt Finanzdaten grafisch und tabellarisch dar. Je nach Auswahl können Buchungen nach Einnahmen oder Ausgaben sowie Kontostände betrachtet werden. Die Filter ermöglichen die Einschränkung nach Zeitraum und Konten; die Diagramme erleichtern den Vergleich der Werte.
<div>
<img src="images/06-auswertungen.webp" alt="Finanzielle Auswertungen mit Diagramm" width="430">
<img src="images/07-auswertung.png" alt="Finanzielle Auswertungen mit Diagramm" width="430">
</div>

*Abbildung 5: Auswertung der Ausgaben nach Kategorien mit Kreisdiagramm und Kontostand mit Saülediagramm.*

---

# 8. Tests

Die Anwendung wurde durch manuelle Funktionsprüfungen mit Beispieldaten überprüft. Dabei standen die wichtigsten Abläufe der Finanzverwaltung und die korrekte Aktualisierung der Kontostände im Mittelpunkt.

| Prüfbereich | Prüfinhalt |
|---|---|
| Konten und Kategorien | Anlegen, Bearbeiten und Löschen von Einträgen |
| Buchungen | Erfassen, Ändern und Löschen von Einnahmen und Ausgaben |
| Überweisungen | Übertragen von Beträgen zwischen zwei eigenen Konten |
| Kontostände | Berücksichtigung von Anfangssaldo, Buchungen sowie eingehenden und ausgehenden Überweisungen |
| Filter | Auswahl von Zeiträumen, Konten und Kategorien sowie Aktualisierung der angezeigten Daten |
| Auswertungen | Kontrolle der tabellarischen und grafischen Darstellung für die ausgewählten Filter |

Die grundlegenden Abläufe wurden während der Entwicklung ausprobiert. Insbesondere wurden die Filter sowie das Löschen von Buchungen und Überweisungen geprüft. Ein separates automatisiertes Testprojekt ist im vorliegenden Projektstand nicht enthalten; die Prüfung erfolgte manuell über die Benutzeroberfläche.

# 9. Fazit und Ausblick

Im Rahmen der Projektwoche wurde mit **Finanzübersicht** eine funktionsfähige Webanwendung zur Verwaltung persönlicher Finanzen entwickelt. Die Anwendung ermöglicht die Verwaltung mehrerer Konten und Kategorien, die Erfassung von Einnahmen und Ausgaben, Überweisungen zwischen eigenen Konten sowie die Auswertung der gespeicherten Daten.

Die Projektziele wurden im vorgesehenen grundlegenden Funktionsumfang umgesetzt. Zu den wesentlichen Ergebnissen gehören die benutzerbezogene Verwaltung der Finanzdaten, die zentrale Berechnung der Kontostände und die grafische Darstellung ausgewählter Auswertungen.

Als mögliche Erweiterungen bieten sich eine Budgetplanung, der Import von Kontoauszügen, eine Unterstützung mehrerer Währungen und zusätzliche automatisierte Tests an. Diese Funktionen waren nicht Bestandteil des aktuellen Projektumfangs.

---

*13.12.2026 - Filderstadt - Mariia Bashyrova*
