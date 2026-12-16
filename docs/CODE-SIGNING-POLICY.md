# Code signing policy

Free code signing provided by [SignPath.io](https://about.signpath.io/), certificate by [SignPath Foundation](https://signpath.org/).

## Project identity

- Project: GahNama / گاه‌نما
- Owner and maintainer: Mohammad Sheikhi
- Development team: Quqnoos Team
- Website: https://quqnoos.ir

## Team roles

- Committer and reviewer: Mohammad Sheikhi
- Signing approver: Mohammad Sheikhi

Additional contributors must use pull requests. Changes from contributors who do not have direct commit access must be reviewed before merge.

## Build and signing rules

- Release artifacts must be built from the public source repository by the approved automated workflow.
- Signing requests require manual approval by the signing approver.
- Product name and version metadata must match the release tag.
- The signing process may sign GahNama-owned executables, libraries and installers only.
- Upstream open-source or Microsoft runtime binaries are included under their own licenses and are not signed as GahNama-owned code.
- SHA256 checksums are generated after signing and published with every release.

## Privacy statement

This program does not transfer personal information to networked systems. Network access occurs only when specifically requested by the user for official IranSeda radio playback, opening the Quqnoos website, or opening the official Microsoft .NET download page. See `docs/PRIVACY-FA.md` for details.
