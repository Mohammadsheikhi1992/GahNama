<div align="center">
  <img src="media/banner.png" alt="GahNama — Persian calendar, prayer times and official Iranian radio" width="100%">
</div>

<h1 align="center">GahNama <sub><sup>گاه‌نما</sup></sub></h1>

<p align="center">
  <strong>Iran's calendar, always in sight</strong><br>
  A lightweight Persian (Solar Hijri) calendar widget for Windows 10/11 that sits next to the clock,
  calculates prayer times locally and streams official Iranian radio.
</p>

<p align="center">
  <img alt="version" src="https://img.shields.io/badge/version-3.10.0-6E56FF?style=flat-square">
  <img alt="platform" src="https://img.shields.io/badge/platform-Windows%2010%20%7C%2011%20x64-0078D6?style=flat-square&logo=windows&logoColor=white">
  <img alt=".NET" src="https://img.shields.io/badge/.NET-8.0-512BD4?style=flat-square&logo=dotnet&logoColor=white">
  <img alt="license" src="https://img.shields.io/badge/license-MIT-22C55E?style=flat-square">
  <a href="../../actions/workflows/build.yml"><img alt="Build" src="../../actions/workflows/build.yml/badge.svg"></a>
  <a href="../../releases/latest"><img alt="download" src="https://img.shields.io/badge/download-latest%20release-8B7BFF?style=flat-square&logo=github"></a>
</p>

---

> The full documentation, in-product texts and screenshots are in Persian. This file is a short English overview for international contributors and reviewers.

## What is GahNama?

GahNama shows the current Persian day number on a tray icon next to the Windows clock. One click opens a compact widget with the month calendar, official holidays and occasions, Gregorian/Hijri equivalents, Iran local time, a daily wisdom quote and prayer times for the selected city.

Version 3.10.0 adds an in-app information center (product, install guide, privacy, terms, security) that follows the light/dark theme, and redesigns radio selection as **national / provincial → province → station**.

- Calendar, bundled data and prayer-time calculation work **offline**.
- Only the radio section needs an internet connection.

## Download

Latest release: **[Releases](../../releases/latest)**

| Package | Size | Requirement |
|:--|--:|:--|
| `GahNama-Setup-Full-3.10.0.exe` | ~51 MB | none — recommended, bundles the .NET Desktop Runtime |
| `GahNama-Setup-3.10.0.exe` | ~3.2 MB | .NET Desktop Runtime 8 x64 |
| `GahNama-Portable-3.10.0.zip` | ~620 KB | .NET Desktop Runtime 8 x64, extract before running |
| `GahNama-Portable-Full-3.10.0.zip` | ~62 MB | none — self-contained portable, extract before running |

Checksums for v3.10.0: [`release/v3.10.0/SHA256SUMS-3.10.0.txt`](release/v3.10.0/SHA256SUMS-3.10.0.txt)

```powershell
Get-FileHash .\GahNama-Setup-Full-3.10.0.exe -Algorithm SHA256
```

## Features

- Persian calendar with occasions, official holidays and correct month navigation
- Gregorian and Hijri equivalents, holiday highlighting, daily wisdom quote
- Offline prayer times (Fajr, sunrise, Dhuhr, sunset, Maghrib) using the University of Tehran geophysics method
- 1,137 Iranian cities grouped by province, with the user's selection persisted
- Official Iranian radio: 19 national and 37 provincial IRANSEDA stations
- Live buffering, automatic reconnection, skipping of malformed segments, audio-output watchdog
- Light/dark theme, native WPF UI, bundled Vazirmatn font
- Portable and installer builds, self-contained or framework-dependent

## Screenshots

| Calendar (light) | Calendar (dark) |
|:--:|:--:|
| <img src="media/screenshots/widget-light.png" width="300"> | <img src="media/screenshots/widget-dark.png" width="300"> |

| Radio | Settings &amp; docs |
|:--:|:--:|
| <img src="media/screenshots/radio-light.png" width="280"> | <img src="media/screenshots/settings-light.png" width="280"> |

Screenshots are rendered by the app itself (`--render-widget`, `--render-radio`, …) from the same source as this release.

## Build from source

Requirements: Windows 10/11 x64 and the [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0).

```powershell
dotnet build GahNama.sln -c Release
.\src\GahNama.Modern\bin\Release\net8.0-windows\win-x64\GahNama.exe

# self-tests
.\src\GahNama.Modern\bin\Release\net8.0-windows\win-x64\GahNama.exe --smoke-test
.\src\GahNama.Modern\bin\Release\net8.0-windows\win-x64\GahNama.exe --radio-test 11
```

Publishing and installer steps are described in [DEVELOPMENT.md](DEVELOPMENT.md); code layout in [ARCHITECTURE.md](ARCHITECTURE.md).

## Repository layout

```
src/GahNama.Modern/   WPF application (C#, .NET 8)
assets/               Bundled JSON data and brand assets
docs/                 Product, install, privacy, terms and security documents
installer/            Inno Setup scripts (Persian wizard)
media/                Banner, social preview and screenshots
release/              Release notes and checksums per version
```

## Third-party

| Component | License |
|:--|:--|
| [NAudio](https://github.com/naudio/NAudio) 2.4.0 | MIT |
| [Vazirmatn](https://github.com/rastikerdar/vazirmatn) font | SIL OFL 1.1 |
| [Iran City Coordinates](https://github.com/arnpacc/iran-city-coordinates) | MIT |

See [THIRD-PARTY-NOTICES.md](src/GahNama.Modern/THIRD-PARTY-NOTICES.md).

## Contributing

Bug reports, feature ideas and pull requests are welcome. For larger changes, please open an issue first so we can agree on the approach. See [CONTRIBUTING.md](CONTRIBUTING.md) and use [Discussions](../../discussions) for questions.

## License

Source code is released under the **MIT License** — see [LICENSE](LICENSE). The “GahNama” and “Quqnoos” names and marks belong to their owners; the license does not grant attribution of modified builds to the official team.

© 2026 Mohammad Sheikhi and Quqnoos Team · [quqnoos.ir](https://quqnoos.ir)

GahNama is not affiliated with or endorsed by Islamic Republic of Iran Broadcasting (IRIB) or the IRANSEDA service. Audio content belongs to its respective broadcasters.
