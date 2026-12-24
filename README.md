<p align="center">
  <img src="assets/icon.png" alt="Lamina icon" width="88" />
</p>

<h1 align="center">Lamina</h1>

<p align="center">
  <strong>MPL-2.0 licensed .NET 10 OpenVR overlay runtime and native multi-pointer Direct2D UI toolkit by K-Lab.</strong>
</p>

<p align="center">
  <a href="LICENSE"><img alt="License: MPL-2.0" src="https://img.shields.io/badge/License-MPL--2.0-brightgreen.svg" /></a>
  <img alt=".NET 10" src="https://img.shields.io/badge/.NET-10.0-512BD4.svg" />
  <img alt="Platform: Windows (D2D)" src="https://img.shields.io/badge/D2D%20Backend-Windows%2010%2B-0078D6.svg" />
</p>

Designed for high-refresh-rate SteamVR overlay applications, **Lamina** decouples 3D spatial overlay hosting from 2D UI rendering and ships a lightweight retained-mode UI tree built from the ground up for independent dual-hand (multi-pointer) interaction.

---

## Package Architecture

Lamina is organized into four focused NuGet packages with strict one-way layering:

| Package | Target Framework | Purpose |
| --- | --- | --- |
| `KLab.Lamina.Abstractions` | `net10.0` | UI-engine-agnostic overlay surface contracts (`IVrOverlayFrameSurface`), multi-pointer input sink (`IVrPanelInputSink`), immutable pointer events (`VrPointerEvent`), and cross-panel routing (`MultiPointerPanelRouter`). |
| `KLab.Lamina` | `net10.0` | SteamVR / OpenVR overlay host (`VrOverlayBackend`, `OpenVrOverlayDriver`), 3D spatial pose math (`SpatialPoseMath`, `OverlayNodePose`), deterministic dual-hand ray arbitration (`SpatialHitArbiter`), action-set grace tracking (`VrHandActionTracker`), per-hand modal-block action-set routing & safety validation (`VrModalActionSetRouter`, `VrOverrideAvailabilityCache`), and per-frame coordination (`VrOverlaySceneCoordinator`). Bundles `OpenVRBindings.dll`. |
| `KLab.Lamina.Ui` | `net10.0` | Retained-mode UI control tree (`UiRoot`, `Panel`, `Stack`, `Grid`, `Button`, `Toggle`, `Slider`, `ScrollView`, `ListView`, `TextBlock`, `Icon`, `Thumbnail`), v2.1 `Theme` / `ThemeService`, vector icons, animations, per-pointer hover/capture state, and VR click-slop tolerance. |
| `KLab.Lamina.D2D` | `net10.0-windows10.0.19041.0` | Zero-copy Direct3D 11 / Direct2D 1 / DirectWrite renderer (`VrD3D11Device`, `D2DDrawContext`, `TextLayoutCache`) and double-buffered shared-texture swap chain (`SharedTextureSwapChain`, `D2DPanelSurfaceHost`). |

```text
KLab.Lamina.D2D ──► KLab.Lamina.Ui ──► KLab.Lamina.Abstractions ◄── KLab.Lamina
```

`KLab.Lamina` never depends on `KLab.Lamina.Ui` or `KLab.Lamina.D2D`, so you can pair the OpenVR spatial runtime with Lamina's Direct2D UI or with any custom texture-producing UI backend.

---

## Key Capabilities

- **Native Dual-Hand Multi-Pointer Routing**: Left and right controllers maintain isolated hover, press, drag, and capture state (`PointerId`) both across panels (`MultiPointerPanelRouter`) and within a single panel (`UiRoot`), with 28 px VR click-slop tolerance.
- **Deterministic Spatial Hit Arbitration**: `SpatialHitArbiter` resolves overlapping overlays using a 2.5 cm coplanar depth band (`SortOrder` tie-breaking) and a 6 mm foreground seam guard to prevent accidental ray click-through.
- **Transient Action-Set Grace Window**: `VrHandActionTracker` absorbs short (3-tick) action-binding dropouts during SteamVR action-set switches without releasing held triggers or drags.
- **Per-Hand Modal-Block Action-Set Routing**: `VrModalActionSetRouter` pre-allocates the 4-slot `(left, right)` `VRActiveActionSet_t[]` table for zero-allocation 90 Hz `UpdateActionState` calls with per-hand `ulRestrictedToDevice` isolation, provides `ValidateModalBlockPaths` to ensure modal-block action sets never hijack `*_touch`, `skeleton_*`, or `/pose/*` channels, and pairs with `VrOverrideAvailabilityCache` to throttle `steamvr.globalActionSetPriority` queries.
- **Zero-Copy Shared-Texture Double Buffering & Context Concurrency**: `VrD3D11Device` exposes a leaf `ContextLock` + `FlushContext()` to serialize multi-call D3D11 immediate-context operations across threads; `D2DDrawContext` validates cached target bitmaps against `(NativePointer, Width, Height, Format)`; `SharedTextureSwapChain` renders Direct2D directly onto `IDXGISurface` backed by `D3D11` shared textures (`BGRA8`, premultiplied alpha), skips GPU draw calls on clean frames, and defers retirement of resized buffers for at least 3 frames.
- **90 Hz Zero-Allocation Hot Paths**: `SpatialHitArbiter.ResolveRay`, `VrOverlaySceneCoordinator.ResolveAttachedPoses`, `Control.HitTest`, `Stack`, `Grid`, `ListView`, and `D2DDrawContext.FillLinearGradientRoundedRect` reuse internal scratch buffers for steady-state zero managed allocation.
- **Capture-Safe Panel Updates**: `D2DPanelSurfaceHost` queues `SetContent` and `Resize` requests while any pointer holds active capture and flushes them seamlessly on release.

---

## Theme System & v2.1 Material Tokens

`KLab.Lamina.Ui` ships an immutable `Theme` record and a reactive `ThemeService` (supporting runtime `FontScale` in `[0.8, 1.25]` and per-host background transparency in `[0%, 90%]` for `Current`, `SettingsTheme`, and `HintTheme`).

The **v2.1** default theme (`Theme.Default`) uses a translucent frosted charcoal + amber palette with layered surface, border, and specular top-highlight tokens:

| Category | Tokens (`Theme.Default`) | Purpose |
| --- | --- | --- |
| **Surface & Gradient** | `Panel` (`#E014161B`), `PanelTopTint` (`#EA1C2029`), `Control` (`#CC242833`), `Hover` (`#E63B2C1E`), `Pressed` (`#F04E3119`), `Selected` (`#D8382618`), `DisabledControl` (`#801A1D24`), `Popup` (`#EB161920`), `Section` (`#B81A1E28`), `Dialog` (`#EB14161B`), `ContentPanel` (`#EB1A1D24`), `NavigationPanel` (`#E6151820`), `Accent` (`#FF9D42`) | Translucent depth layers for spatial overlays and interactive controls. |
| **Border & Specular Highlight** | `TopHighlight` (`#30FFFFFF`), `Border` (`#22FFFFFF`), `ControlBorder` (`#26FFFFFF`), `StrongBorder` (`#55FFFFFF`), `SelectedBorder` (`#D0FF9D42`), `Divider` (`#1EFFFFFF`) | Crisp edge definition and subtle 1 px top-edge elevation highlight. |
| **Radii & Stroke Metrics** | `PanelRadius` (`18f`), `ControlRadius` (`10f`), `PanelBorderWidth` (`1f`), `ControlBorderWidth` (`1f`) | Consistent rounded geometry for panels and controls. |

### Panel & Button Material Rendering (D2D Support)

- **`Panel`** exposes `Background`, `BackgroundBottom`, `TopHighlightColor`, `BorderColor`, `BorderWidth`, and `CornerRadius`. When both `Background` and `BackgroundBottom` are non-transparent, `Panel` renders a vertical linear gradient via `IDrawContext.FillLinearGradientRoundedRect` and an inset 1 px top specular highlight when `TopHighlightColor` is set.
- **`Button`** smoothly animates hover (`0.11s`) and press (`0.07s`) transitions across `Control` / `Selected` / `Hover` / `Pressed` fills, interpolates `ControlBorder` toward `SelectedBorder`, and modulates `TopHighlight` elevation (while supporting `Borderless` and `Disabled` states).
- **`D2DDrawContext`** implements `FillLinearGradientRoundedRect` natively with Direct2D `ID2D1LinearGradientBrush`; custom `IDrawContext` implementations inherit a default solid-fill fallback automatically.

---

## Installation

### Option 1: Static NuGet V3 Feed

Lamina publishes prebuilt packages to a static NuGet V3 feed hosted on the `feed` branch of this repository. Add a `NuGet.config` to your solution:

```xml
<?xml version="1.0" encoding="utf-8"?>
<configuration>
  <packageSources>
    <add key="nuget.org" value="https://api.nuget.org/v3/index.json" />
    <add key="klab-lamina" value="https://raw.githubusercontent.com/k-neco-lab/lamina/feed/index.json" />
  </packageSources>
</configuration>
```

Then reference the packages you need in your `.csproj`:

```xml
<ItemGroup>
  <PackageReference Include="KLab.Lamina.Abstractions" Version="0.3.0" />
  <PackageReference Include="KLab.Lamina" Version="0.3.0" />
  <PackageReference Include="KLab.Lamina.Ui" Version="0.3.0" />
  <PackageReference Include="KLab.Lamina.D2D" Version="0.3.0" />
</ItemGroup>
```

### Option 2: Local `.nupkg` Folder

After packing locally with `dotnet pack`, point NuGet at the output directory:

```bash
dotnet nuget add source ./artifacts/nupkgs --name lamina-local
```

---

## Quickstart

Render a v2.1 frosted-material Direct2D panel and register it with `VrOverlaySceneCoordinator`:

```csharp
using KLab.Lamina;
using KLab.Lamina.D2D;
using KLab.Lamina.Ui;

using var gpu = new VrD3D11Device(adapterIndex: 0, allowWarpFallback: true);
using var surface = new D2DPanelSurfaceHost(
    id: "main",
    device: gpu,
    drawContext: null,
    width: 640,
    height: 360,
    sortOrder: 10,
    widthMeters: 0.64f);

var theme = Theme.Default;

var actionButton = new Button { Width = 180f, Height = 44f };
actionButton.SetContent(new TextBlock("Click Me", 16f));
actionButton.Clicked += () => Console.WriteLine("Clicked!");

var content = new Stack
{
    Orientation = Orientation.Vertical,
    Spacing = 14f,
};
content.Add(new TextBlock("Hello from Lamina", 20f) { Weight = FontWeight.SemiBold });
content.Add(actionButton);

var rootPanel = new Panel
{
    Background = theme.PanelTopTint,
    BackgroundBottom = theme.Panel,
    TopHighlightColor = theme.TopHighlight,
    BorderColor = theme.Border,
    BorderWidth = theme.PanelBorderWidth,
    CornerRadius = theme.PanelRadius,
    Padding = new Thickness(theme.PanelPadding),
};
rootPanel.Add(content);

surface.SetContent(rootPanel);

using var backend = new VrOverlayBackend();
using var coordinator = new VrOverlaySceneCoordinator(backend: backend);
coordinator.RegisterPanel(
    surface,
    sharedTextureProvider: () => surface.FrontSharedHandle);

// Per frame: render dirty UI surfaces, then step dual-hand spatial arbitration & OpenVR sync.
surface.RenderIfDirty();
coordinator.StepFrame(Array.Empty<(int PointerId, VrHandRawSample Sample)>(), timestampSeconds: 0.0);
```

---

## Requirements

- **.NET 10 SDK** (`net10.0`)
- **Windows 10 (19041) or later** for `KLab.Lamina.D2D` and GPU tests (uses the local Direct3D 11 hardware adapter, with opt-in WARP fallback via `allowWarpFallback: true`)
- **SteamVR / OpenVR runtime** for live overlay presentation (all unit tests run headless without a running SteamVR session)
- **Python 3.10+** (optional, only for running `scripts/publish-feed.py`)

---

## Build, Test & Package

```bash
# Build all libraries and tests
dotnet build Lamina.sln -c Release

# Run the test suite (spatial, multi-pointer UI, v2.1 theme/material, and D2D GPU tests)
dotnet test Lamina.sln -c Release

# Pack all four NuGet packages into artifacts/nupkgs
dotnet pack Lamina.sln -c Release -o artifacts/nupkgs
```

To generate or update the static NuGet V3 feed locally (zero GitHub Actions required):

```bash
# Dry-run generation into a local directory for inspection
python3 scripts/publish-feed.py --nupkgs artifacts/nupkgs --out artifacts/feed

# Commit to the orphan `feed` branch and push to origin/feed
python3 scripts/publish-feed.py --nupkgs artifacts/nupkgs --branch feed --push
```

---

## Repository Structure

```text
lamina/
├── assets/                          # Official K-Lab Lamina icon (icon.png, icon.svg)
├── scripts/
│   └── publish-feed.py              # Static NuGet V3 feed generator & branch publisher
├── src/
│   ├── KLab.Lamina.Abstractions/    # Layer 1 contracts, pointer events, cross-panel router
│   ├── KLab.Lamina/                 # OpenVR host, spatial math, hit arbiter, coordinator
│   ├── KLab.Lamina.Ui/              # Retained-mode UI controls, Theme/ThemeService, icons
│   └── KLab.Lamina.D2D/             # Direct3D 11 / Direct2D 1 / DirectWrite renderer
├── tests/
│   └── KLab.Lamina.Tests/           # Spatial, multi-pointer UI, theme/material, and D2D GPU tests
├── vendor/
│   └── openvr/                      # Valve OpenVR SDK headers, C# bindings, and DLL (BSD-3-Clause)
├── Directory.Build.props            # Shared version, NuGet package metadata, icon & README packing
└── Lamina.sln
```

---

## Documentation & Community

- [Feature Map](FEATURE_MAP.md) — module-by-module architecture and verification overview
- [Changelog](CHANGELOG.md) — release history and notable changes
- [Contributing](CONTRIBUTING.md) — development setup, layering rules, and pull request guidelines
- [Security Policy](SECURITY.md) — vulnerability reporting and supported versions
- [Third-Party Notices](THIRD_PARTY_NOTICES.md) — bundled and referenced third-party software licenses

---

## License

Lamina is licensed under the **Mozilla Public License 2.0 (MPL-2.0)**. See [LICENSE](LICENSE) for full details.

Third-party components (including Valve OpenVR in `vendor/openvr/` and Vortice.Windows packages) are subject to their respective licenses; see [THIRD_PARTY_NOTICES.md](THIRD_PARTY_NOTICES.md).
