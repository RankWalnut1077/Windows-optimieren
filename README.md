# Windows Optimieren

Ein kleines Windows-11-Desktopprogramm für Hardware-Erkennung und sichere Energieprofile. Ziel ist eine portable Windows-x64-EXE.

## Aktueller Funktionsumfang

- Erkennt beim Start Gerätehersteller und -modell, Prozessor, Grafikkarten, installierten RAM, Windows-Version und ein Laufwerk.
- Erkennt anhand der Gehäuseinformationen automatisch Laptop oder Desktop-PC. Die Geräteart kann manuell korrigiert werden.
- Zeigt das aktuell aktive Windows-Energieprofil an.
- Bietet die Profile Ausgeglichen, Gaming/Höchstleistung, Arbeit/Produktivität und Energiesparen.
- Prüft nach dem Setzen eines Energieprofils, ob Windows das Profil übernommen hat.
- Führt Hardware-Abfragen im Hintergrund aus, damit die Oberfläche währenddessen bedienbar bleibt.
- Öffnet Windows Update für optionale Treiberupdates.

## Wichtige Grenzen

**Die Anwendung installiert derzeit keine Treiber automatisch und nimmt keine umfassenden Windows-Tweaks vor.** Der Treiber-Button öffnet die offiziellen optionalen Treiberupdates von Windows Update. Prüfe jedes angebotene Update und installiere nur Treiber, die ausdrücklich zu deinem Gerät passen. Bei Notebooks ist die Support-Seite des Geräteherstellers oft die beste erste Anlaufstelle; für Grafikkarten kommen die offiziellen Support-Seiten von NVIDIA, AMD oder Intel infrage.

Die vier Profile ändern ausschließlich den Windows-Energiesparplan:
- **Ausgeglichen:** Windows-Standardprofil.
- **Gaming / Maximale Leistung:** Windows-Profil „Höchstleistung“, falls es auf dem Gerät verfügbar ist.
- **Arbeit / Produktivität:** Ausgeglichenes Windows-Profil.
- **Energiesparen:** Windows-Profil „Energiesparmodus“, falls es auf dem Gerät verfügbar ist.

Windows oder der Gerätehersteller können einzelne Energiepläne ausblenden oder nicht unterstützen. In diesem Fall zeigt die App eine Fehlermeldung an und ändert keine weiteren Einstellungen. Die tatsächliche Leistung hängt außerdem von CPU, GPU, Kühlung, Temperatur, Stromversorgung und Herstellereinstellungen ab. Höchstleistung kann besonders bei Laptops mehr Strom verbrauchen und Wärme erzeugen.

## Sicherheit

- Keine Registry-Tweaks oder undokumentierten Systemänderungen.
- Windows Defender, Firewall, Windows Update und Sicherheitsdienste werden nicht deaktiviert.
- Keine Treiber von Drittanbieter-Sammlungen und keine automatischen BIOS-/Firmware-Updates.
- Vor einer Profiländerung wird eine Bestätigung angezeigt.
- Die Anwendung benötigt für die aktuell implementierten Funktionen normalerweise keine Administratorrechte.

## EXE erstellen

GitHub Actions erstellt bei jedem Push auf `main` eine selbstenthaltende Windows-x64-Einzeldatei.

1. Öffne den Tab **Actions** im GitHub-Repository.
2. Wähle den neuesten erfolgreichen Lauf **Build Windows EXE**.
3. Lade unter **Artifacts** das Archiv `WindowsOptimieren-Windows11-x64` herunter.
4. Entpacke das Archiv und starte `WindowsOptimieren.exe`.

Die EXE wurde als .NET-Windows-x64-Anwendung veröffentlicht. Die App muss anschließend auf echten Windows-11-Geräten getestet werden; ein erfolgreicher Build ersetzt keinen Gerätetest.

## Lokal bauen

Voraussetzung: .NET 8 SDK auf Windows.

```powershell
dotnet publish .\src\WindowsOptimieren\WindowsOptimieren.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true
```

Ausgabe: `src/WindowsOptimieren/bin/Release/net8.0-windows/win-x64/publish/WindowsOptimieren.exe`
