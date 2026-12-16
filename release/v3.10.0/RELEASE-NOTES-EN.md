# GahNama 3.10.0

**Released:** 16 December 2026

## What's new

- **In-app information center:** product overview, install guide, privacy policy, terms of use and security policy are now shown inside the app with shortcuts from Settings and the Start menu.
- **RTL information center** consistent with the light and dark themes.
- **Redesigned radio selection:** national or provincial first, then province, then station — 19 national and 37 provincial official IRANSEDA stations.
- **More stable playback:** larger initial buffer, continuous segment fetching and automatic reconnection.
- **Transparent prayer times:** the widget now shows the city horizon, calculation method and coordinates used.
- **Avanis service check:** secure offline calculation is kept while the service HTTPS certificate is expired.

## Downloads

| File | Size | Requirement |
|:--|--:|:--|
| `GahNama-Setup-Full-3.10.0.exe` | ~51 MB | none — recommended |
| `GahNama-Setup-3.10.0.exe` | ~3.2 MB | .NET Desktop Runtime 8 x64 |
| `GahNama-Portable-3.10.0.zip` | ~620 KB | .NET Desktop Runtime 8 x64 |
| `GahNama-Portable-Full-3.10.0.zip` | ~62 MB | none — self-contained portable |

## Requirements

Windows 10 1607+ or Windows 11, x64. Internet is only required for radio streaming.

## Verify

```powershell
Get-FileHash .\GahNama-Setup-Full-3.10.0.exe -Algorithm SHA256
```

See `SHA256SUMS-3.10.0.txt` in the release assets or in `release/v3.10.0/`.

GahNama is not affiliated with IRIB or the IRANSEDA service. Audio content belongs to its respective broadcasters.
