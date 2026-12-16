# Security Policy

## Supported versions

Only the latest stable release receives security fixes. Always download GahNama from the official release page and verify the published `SHA256` hash before running the installer.

## Reporting a vulnerability

Please **do not** open a public issue for security problems. Contact the maintainers directly:

- Website: https://quqnoos.ir
- Phone / Telegram: 09359006837
- Maintainer: Mohammad Sheikhi (Quqnoos Team)

Include in your report:

- GahNama version and Windows version
- Steps to reproduce
- Security impact and, if possible, the log from `%LOCALAPPDATA%\GahNama\Logs\gahnama.log`
- Any screenshot that helps reproduce the issue

Do not include passwords, tokens or personal data.

## Persian summary

اگر آسیب‌پذیری یا رفتار مشکوکی مشاهده کردید، پیش از انتشار عمومی با ما تماس بگیرید: **09359006837** یا از طریق [quqnoos.ir](https://quqnoos.ir). جزئیات کامل در [docs/SECURITY-FA.md](docs/SECURITY-FA.md) آمده است.

## Engineering commitments

- Release builds are produced only from controlled source and official NuGet packages.
- `SHA256` hashes are published for every official artifact.
- The application does not disable Defender or Firewall, does not open inbound ports and does not install a system service.
- Local diagnostics stay on the device unless the user explicitly sends them.
- Code signing is prepared through the SignPath Foundation process; see [docs/CODE-SIGNING-POLICY.md](docs/CODE-SIGNING-POLICY.md).
