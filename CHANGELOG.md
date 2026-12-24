# Changelog

All notable changes to **Lamina** are documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/), and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [0.3.0] - 2026-12-24

### Added
- **D3D11 Shared Device Concurrency & Device-Lost Helpers** (`KLab.Lamina.D2D`):
  - Added `VrD3D11Device.ContextLock` (leaf lock serializing multi-call D3D11 `ImmediateContext` sequences across threads), `VrD3D11Device.FlushContext()`, and `VrD3D11Device.IsDeviceRemoved(Exception?)`.
  - Guarded `CreateImageTexture`, `ReadPixelsBgra`, `Dispose`, and `D2DDrawContext.EndFrame()` flush with `ContextLock`.
- **OpenVR Overlay TexelAspect, Crop, Tracked-Device-Relative & Force-Submit** (`KLab.Lamina`):
  - Added `VrOverlayBackend.ComputeTexelAspect(contentAspect, pixelWidth, pixelHeight)` and `SetContentAspect` with automatic `SetOverlayTexelAspect` synchronization on pixel-size or aspect changes.
  - Added `VrOverlayBackend.SetTextureBounds`, `SetTransformTrackedDeviceRelative` (and `IVrOverlayDriver.SetOverlayTransformTrackedDeviceRelative`), and `SubmitD3D11Texture(..., forceSubmit: true)` while preserving `EColorSpace` across hide/show re-submission.
- **Per-Hand Modal-Block Action-Set Router & Override Cache** (`KLab.Lamina`):
  - Added `VrModalActionSetRouter` with pre-allocated 4-slot `(captureLeft, captureRight)` `VRActiveActionSet_t[]` arrays (`DefaultModalBlockPriority = 0x01000002`, per-hand `ulRestrictedToDevice` isolation, zero 90 Hz allocation) and `ValidateModalBlockPaths` enforcing no `*_touch`, `skeleton_*`, or `/pose/*` bindings in modal-block sets.
  - Added `VrOverrideAvailabilityCache` (5 s throttled + event-invalidated cache for `steamvr.globalActionSetPriority`).

### Changed
- **ABA-Safe D2D Target Bitmap Cache** (`KLab.Lamina.D2D`):
  - `D2DDrawContext.BeginFrame` now validates cached target bitmaps against `(NativePointer, Width, Height, Format)` before reuse and reuses a pre-allocated `GradientStop[2]` buffer in `FillLinearGradientRoundedRect`.
- **90 Hz Hot-Path Zero Managed Allocation** (`KLab.Lamina`, `KLab.Lamina.Ui`):
  - Eliminated per-frame managed allocations in `SpatialHitArbiter.ResolveRay`, `VrOverlaySceneCoordinator.ResolveAttachedPoses`, `Control.HitTest` / `ContainerControl.HitTest` (removed LINQ `Children.Reverse()`), `Stack`, `Grid`, `ListView`, and `UiRoot.CancelAllPointers` / `DetachSubtree`.

## [0.2.1] - 2026-12-24

### Added
- **Help Vector Icon** (`KLab.Lamina.Ui`):
  - Added standard `"help"` (`?` inside a circle matching `"info"` stroke/proportion conventions) to `IconShapes` and `IconCatalog`.
- **Targeted D2D Target Cache Eviction** (`KLab.Lamina.D2D`):
  - Upgraded `D2DDrawContext` to cache per-texture `ID2D1Bitmap1` render targets and added `ReleaseTargetCache(ID3D11Texture2D?)`, `HasCachedTarget(ID3D11Texture2D)`, and `CachedTargetCount`.
  - Updated `D2DPanelSurfaceHost` resize and dispose paths to release only the retired/owned textures instead of clearing the global target cache for other panels sharing the same `D2DDrawContext`.

### Changed
- **Multi-Frame Deferred Texture Retirement** (`KLab.Lamina.D2D`):
  - Upgraded `SharedTextureSwapChain` from a single `retiredTexture` slot to a frame-counted `>= 3`-frame deferred disposal queue (`DefaultDeferredRetirementFrames = 3`, `DeferredRetirementFrames`, `DeferredRetirementCount`), preventing premature disposal of shared textures still sampled by `vrcompositor` during consecutive resizes while guaranteeing full cleanup on `Dispose()`.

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
