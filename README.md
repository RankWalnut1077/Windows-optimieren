# Windows Optimieren

Windows-11-Profilmanager mit Hardware-Erkennung und einem Einstieg zu offiziellen Treiberupdates.

## Hardware-Check beim Start
- Erkennt automatisch Desktop-PC oder Laptop sowie Hersteller, Modell, CPU, Grafikkarte, RAM, Windows-Version und Laufwerke.
- Desktop-PC oder Laptop kann auch manuell ausgewählt werden.
- Die erkannten Daten dienen als Grundlage für gerätespezifische Optimierungsempfehlungen.

## Treiber
- Der Treiber-Button öffnet Windows Update > Erweiterte Optionen > Optionale Updates.
- Prüfe angebotene Treiber vor der Installation. Bei Grafikkarten sind die offiziellen Support-Seiten von NVIDIA, AMD oder Intel sinnvoll; bei Notebooks zuerst die Support-Seite des Laptop-Herstellers prüfen.
- Die App lädt aktuell keine Treiber selbst herunter und installiert sie nicht automatisch. So wird kein unpassender Treiber ungefragt installiert.

## Sicherheit
- Änderungen sind aktuell auf Windows-Energieprofile beschränkt.
- Keine Registry-Tweaks, keine deaktivierten Sicherheitsdienste, Updates, Defender- oder Treiberfunktionen.
- Gaming/Maximale Leistung kann Stromverbrauch und Temperatur erhöhen. Bei Laptops nur am Netzteil verwenden und für ausreichende Kühlung sorgen.
- Vor Energieprofil-Änderungen erscheint eine Bestätigung.

## Lokal bauen
Voraussetzung: .NET 8 SDK auf Windows.

```powershell
dotnet publish .\src\WindowsOptimieren\WindowsOptimieren.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true
```

Ausgabe: `src/WindowsOptimieren/bin/Release/net8.0-windows/win-x64/publish/WindowsOptimieren.exe`
