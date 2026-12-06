# Compilarea CWKey pe Windows

1. Instalează **.NET 8 SDK** (x64) de la Microsoft: <https://dotnet.microsoft.com/download/dotnet/8.0>
2. Dezarhivează proiectul, de exemplu în `D:\skimmer cw\cwkey`.
3. Deschide **Command Prompt** sau **PowerShell** în acel folder și rulează:

```
dotnet test -c Release
dotnet run -c Release --project src\HfSunSdr.App
```

Prima comandă descarcă pachetele (Avalonia, ONNX Runtime, SQLite) și rulează testele automate. A doua pornește CWKey.

## Un singur fișier CWKey.exe

```
dotnet publish src\HfSunSdr.App -c Release -r win-x64 -o publish
```

Programul gata de folosit apare în folderul `publish`.

## Installerul (opțional)

Cu **Inno Setup 6** instalat:

```
"C:\Program Files (x86)\Inno Setup 6\ISCC.exe" /DMyVersion=0.7.0 /DSrcDir=..\..\publish packaging\windows\CWKey.iss
```

Installerul `CWKey-Setup.exe` apare în `dist-installer`. Întreabă limba (italiană, engleză sau română) și instalează manualul potrivit.

## Pe GitHub

Dacă pui proiectul într-un repository GitHub, fluxul `.github/workflows/build.yml` compilează singur pentru Windows, Linux și macOS la fiecare push.
