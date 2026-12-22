# Changelog

All notable changes to **Lamina** are documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/), and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [0.2.0] - 2026-12-22

### Added
- **v2.1 Theme & Panel Material Tokens** (`KLab.Lamina.Ui`, `KLab.Lamina.D2D`):
  - Added `Theme.PanelTopTint` (`#EA1C2029`) and `Theme.TopHighlight` (`#30FFFFFF`) surface and specular-edge tokens to the default dark frosted charcoal + amber palette.
  - Added `Panel.BackgroundBottom` (vertical linear gradient fill) and `Panel.TopHighlightColor` (inset 1 px top-edge highlight).
  - Added `IDrawContext.FillLinearGradientRoundedRect` with a default solid-fill fallback and a native Direct2D `ID2D1LinearGradientBrush` implementation in `D2DDrawContext`.
  - Added dynamic `TopHighlight` elevation accent to `Button` rendering.
  - Added `ThemeAndPanelMaterialTests` covering v2.1 palette defaults, gradient/highlight rendering, fallback behavior, and flat right-angle panels.
- **Brand & Packaging Assets**:
  - Added the official K-Lab Lamina stepped double-plate icon (`assets/icon.png` and `assets/icon.svg`) and wired `assets/icon.png` into NuGet package metadata.
- **Open-Source Documentation**:
  - Added `THIRD_PARTY_NOTICES.md`, `CHANGELOG.md`, `CONTRIBUTING.md`, `SECURITY.md`, and GitHub issue templates (`.github/ISSUE_TEMPLATE/`).
  - Updated `README.md` with v2.1 theme/material documentation, verified quickstart example, and repository layout.

### Changed
- **License**: Switched project license from MIT to **Mozilla Public License 2.0 (`MPL-2.0`)** across `LICENSE`, NuGet package metadata (`Directory.Build.props`), source headers, and documentation.
- Standardized studio branding in NuGet metadata and documentation to **K-Lab**.
- Refined `Theme.Default` translucent surface/border alpha values and increased default corner radii (`PanelRadius`: `12f` -> `18f`, `ControlRadius`: `6f` -> `10f`).
- Sanitized sample overlay header text in `D2DGpuTests` to a neutral `"K-Lab Lamina Overlay"` string.

## [0.1.0] - 2026-11-26

### Added
- Initial standalone release of the four Lamina NuGet packages:
  - `KLab.Lamina.Abstractions`: `IVrOverlayFrameSurface`, `IVrPanelInputSink`, `VrPointerEvent`, and `MultiPointerPanelRouter`.
  - `KLab.Lamina`: `SpatialPoseMath`, `OverlayNodePose`, `IOverlayRaycaster` (`GeometricOverlayRaycaster`, `OpenVrOverlayRaycaster`), `SpatialHitArbiter`, `VrHandActionTracker`, `VrOverlayBackend`, `OpenVrOverlayDriver`, and `VrOverlaySceneCoordinator`.
  - `KLab.Lamina.Ui`: Retained-mode multi-pointer UI tree (`UiRoot`, `Panel`, `Stack`, `Grid`, `ScrollView`, `ListView`, `Button`, `Toggle`, `Slider`, `TextBlock`, `Icon`, `Thumbnail`), `Theme`, `ThemeService`, vector icon catalog, and animation tweening.
  - `KLab.Lamina.D2D`: `VrD3D11Device`, `SharedTextureSwapChain`, `D2DDrawContext`, `TextLayoutCache`, `D2DTextureHandle`, and `D2DPanelSurfaceHost`.
- Shared NuGet packaging metadata (`Directory.Build.props`) and local static NuGet V3 feed publisher (`scripts/publish-feed.py`).
- Comprehensive unit and GPU test suite (`tests/KLab.Lamina.Tests`).
