# Windows Optimieren

Ein transparenter Windows-11-Profilmanager für Gaming, Arbeit, Ausgeglichen und Energiesparen.

## Sicherheit
- Änderungen sind auf Windows-Energieprofile beschränkt.
- Keine Registry-Tweaks, keine deaktivierten Sicherheitsdienste, Updates, Defender- oder Treiberfunktionen.
- Gaming/Maximale Leistung kann den Stromverbrauch und die Temperatur erhöhen. Bei Laptops nur am Netzteil verwenden und für ausreichende Kühlung sorgen.
- Die App zeigt vor der Änderung eine Bestätigung und kann jederzeit auf Ausgeglichen zurückstellen.

## Starten
Die fertige portable EXE wird nach erfolgreichem GitHub-Actions-Build als Workflow-Artefakt bereitgestellt. Sie benötigt Windows 11 x64 und .NET wird durch die Self-contained-Veröffentlichung mitgeliefert.

## Lokal bauen
Voraussetzung: .NET 8 SDK auf Windows.

```powershell
dotnet publish .\src\WindowsOptimieren\WindowsOptimieren.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true
```

Ausgabe: `src/WindowsOptimieren/bin/Release/net8.0-windows/win-x64/publish/WindowsOptimieren.exe`
