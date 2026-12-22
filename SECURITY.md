# Security Policy

## Supported Versions

Security fixes are applied to the `main` branch and included in subsequent package releases.

| Version | Supported |
| --- | --- |
| `main` / latest release | Yes |
| Older pre-1.0 releases | Best effort |

## Reporting a Vulnerability

Please **do not** report security vulnerabilities through public GitHub issues.

Instead, report them privately using GitHub Security Advisories:

- **GitHub Security Advisory**: <https://github.com/k-neco-lab/lamina/security/advisories/new>

When reporting, please include:

- Affected package(s) (`KLab.Lamina.Abstractions`, `KLab.Lamina`, `KLab.Lamina.Ui`, `KLab.Lamina.D2D`) and version or commit hash.
- A clear description of the vulnerability and potential impact (for example: memory safety issues in unsafe D3D11/Direct2D interop, OpenVR P/Invoke boundary bugs, or NuGet feed integrity issues).
- Minimal reproduction steps or proof-of-concept code, if available.

## Response Expectations

- We aim to acknowledge receipt of security reports within **72 hours**.
- Confirmed vulnerabilities will be investigated, patched on `main`, and published with a coordinated disclosure note in `CHANGELOG.md` and the GitHub Security Advisory.
