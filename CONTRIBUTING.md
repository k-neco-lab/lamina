# Contributing to Lamina

Thank you for your interest in contributing to **Lamina** by **K-Lab**!

## Prerequisites

- **.NET 10 SDK** (`net10.0`)
- **Windows 10 (build 19041) or later** to build `KLab.Lamina.D2D` and run the Direct2D/Direct3D 11 GPU test suite (tests run against a local D3D11 hardware adapter or WARP; no running SteamVR session is required for unit tests).
- **Python 3.10+** (only needed if modifying or testing `scripts/publish-feed.py`).

## Getting Started

```bash
git clone https://github.com/k-neco-lab/lamina.git
cd lamina
dotnet build Lamina.sln -c Release
dotnet test Lamina.sln -c Release
```

## Architecture & Layering Rules

Please preserve Lamina's strict package dependency boundaries:

```text
KLab.Lamina.D2D ──► KLab.Lamina.Ui ──► KLab.Lamina.Abstractions ◄── KLab.Lamina
```

- `KLab.Lamina.Abstractions` must remain free of UI framework and platform-specific dependencies.
- `KLab.Lamina` must never depend on `KLab.Lamina.Ui` or `KLab.Lamina.D2D`.
- `KLab.Lamina.Ui` must remain platform-agnostic (`net10.0`) and interact with renderers solely through `IDrawContext` / `ITextMeasurer`.
- Platform-specific Direct3D 11 / Direct2D / DirectWrite code belongs exclusively in `KLab.Lamina.D2D`.

## Coding Standards

- All projects enable `<Nullable>enable</Nullable>` and `<TreatWarningsAsErrors>true</TreatWarningsAsErrors>`. Ensure builds are warning-free.
- Keep public APIs minimal, well-typed, and backwards-compatible where possible. When adding new `IDrawContext` methods, prefer default interface implementations to avoid breaking custom backends.
- Add or update unit tests in `tests/KLab.Lamina.Tests/` for behavioral changes, bug fixes, and new controls or theme tokens.
- Keep `FEATURE_MAP.md` and `CHANGELOG.md` (`[Unreleased]`) in sync when adding public capabilities.

## Submitting a Pull Request

1. Fork the repository and create a feature or fix branch from `main`.
2. Keep commits focused and use clear, descriptive commit messages (e.g., `feat(ui): ...`, `fix(spatial): ...`, `docs: ...`).
3. Verify `dotnet build Lamina.sln -c Release` and `dotnet test Lamina.sln -c Release` pass locally.
4. Open a pull request describing **what** changed, **why**, and how you verified it.

## Licensing

By contributing to Lamina, you agree that your contributions will be licensed under the project's [Mozilla Public License 2.0 (MPL-2.0)](LICENSE).
