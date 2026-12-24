# Lamina Feature Map

## Packages

### `KLab.Lamina.Abstractions` (`src/KLab.Lamina.Abstractions/`)
- `IVrOverlayFrameSurface`: Frame surface contract for dirty-checked rendering and shared GPU texture handoff.
- `IVrPanelInputSink`: Multi-pointer input receiver contract (`PointerMove`, `PointerDown`, `PointerUp`, `PointerScroll`, `PointerLeave`, `PointerCancel`).
- `VrPointerEvent`: Immutable pointer event payload with `PointerId`, UV/pixel coordinates, and scroll delta.
- `MultiPointerPanelRouter`: Per-pointer cross-panel hover, press capture, 28 px VR click-slop anchor, and tracking-loss cancellation.

### `KLab.Lamina` (`src/KLab.Lamina/`)
- `SpatialPoseMath`: OpenVR 3x4 / `Matrix4x4` conversions, world-space ray generation, and attached/docked child pose transforms.
- `OverlayNodePose`: Hierarchical spatial panel pose representation.
- `IOverlayRaycaster` / `GeometricOverlayRaycaster` / `OpenVrOverlayRaycaster`: Pluggable ray-panel intersection backends.
- `SpatialHitArbiter`: Authoritative per-frame ray arbitration with 2.5 cm coplanar depth banding (`SortOrder`), 6 mm foreground seam guard, and zero-allocation scratch buffers.
- `VrHandActionTracker`: Hand pose/action sampler with 3-tick deactivation grace window to prevent transient binding dropouts.
- `VrModalActionSetRouter` & `VrOverrideAvailabilityCache`: Zero-allocation 4-slot per-hand modal-block `VRActiveActionSet_t[]` router (`DefaultModalBlockPriority = 0x01000002`), modal-block path validator (`ValidateModalBlockPaths` rejecting `*_touch`, `skeleton_*`, `/pose/*`), and throttled/event-invalidated `globalActionSetPriority` cache.
- `IVrOverlayDriver` / `OpenVrOverlayDriver` / `VrOverlayBackend`: SteamVR `IVROverlay` lifecycle, absolute & tracked-device-relative transforms, sort order, curvature, `ComputeTexelAspect`/`SetContentAspect` aspect locking, `SetTextureBounds` crop, and zero-copy D3D11 shared texture submission (`forceSubmit` & color-space preservation).
- `VrOverlaySceneCoordinator`: End-to-end per-frame coordinator combining zero-allocation pose resolution, dual-hand ray arbitration, pointer routing, and overlay submission.

### `KLab.Lamina.Ui` (`src/KLab.Lamina.Ui/`)
- `UiRoot`: Retained-mode UI root with per-pointer hover/capture maps, layout pass, dirty tracking, and VR click-slop handling.
- `Controls/`: `Control`, `ContainerControl`, `Panel`, `Stack`, `Grid`, `ScrollView`, `ScrollState`, `ListView`, `Button`, `Toggle`, `Slider`, `TextBlock`, `Icon`, `Thumbnail`.
- `Drawing/`: `IDrawContext`, `Color`, `Geometry`, `Text`, `VectorPath`.
- `Icons/`: `IconCatalog`, `IconShapes` (including `"help"` `?` vector icon).
- `Animation/`: `Tween`.
- `Theme` / `ThemeService`: Light/dark semantic color tokens, panel material tokens (v2.1 `Theme` + `Panel`/`Button` surface & border styling via `IDrawContext`/`D2DDrawContext`), and theme switching.

### `KLab.Lamina.D2D` (`src/KLab.Lamina.D2D/`)
- `VrD3D11Device`: D3D11 + D2D1 + DirectWrite device initialization (hardware with WARP fallback), leaf `ContextLock` + `FlushContext()` for thread-safe multi-call immediate-context serialization, and `IsDeviceRemoved(Exception?)` chain inspection.
- `SharedTextureSwapChain`: Double-buffered `BGRA8` `ResourceOptionFlags.Shared` swap chain with a `>= 3`-frame deferred retirement queue on resize and full cleanup on dispose.
- `D2DDrawContext` & `TextLayoutCache`: Zero-copy Direct2D/DirectWrite `IDrawContext` implementation with premultiplied alpha, ABA-safe `(NativePointer, Width, Height, Format)` per-texture target bitmap caching with targeted `ReleaseTargetCache`, zero-alloc gradient stops, `ContextLock`-serialized flush, and cached text layouts.
- `D2DTextureHandle`: Opaque `ITextureHandle` wrapper over D3D11 textures.
- `D2DPanelSurfaceHost`: Combines `UiRoot`, `SharedTextureSwapChain`, and `D2DDrawContext` into an `IVrOverlayFrameSurface` + `IVrPanelInputSink`.

## Verification (`tests/KLab.Lamina.Tests/`)
- `Ui/MultiPointerPanelRouterTests.cs`, `Ui/MultiPointerUiTests.cs`, `Ui/ThemeAndPanelMaterialTests.cs` & `Ui/IconCatalogTests.cs`: Cross-panel and in-panel multi-pointer hover, capture, click-slop, cancel semantics, v2.1 theme/panel material rendering, and `"help"` icon resolution.
- `D2D/D2DGpuTests.cs` & `D2D/DeferredDisposalQueueTests.cs`: Real D3D11/D2D1 GPU rendering, premultiplied alpha readback, shared texture swap-chain double buffering, 20-frame consecutive resize `>= 3`-frame deferred retirement, and multi-panel target cache isolation.
- `Spatial/SpatialHitArbiterTests.cs`, `SpatialPoseMathTests.cs`, `VrHandActionTrackerTests.cs`, `VrModalActionSetRouterTests.cs`, `VrOverlayBackendTests.cs`, `VrOverlaySceneCoordinatorTests.cs`, `ZeroAllocationHotPathTests.cs`: Coplanar arbitration, seam lock, pose math, action grace ticks, per-hand modal-block isolation & manifest safety validation, texel-aspect/crop/force-submit overlay backend, full scene coordination, and 90 Hz zero-allocation regressions.
