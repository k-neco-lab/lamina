# Third-Party Notices

**Lamina** (developed by **K-Lab**) incorporates or depends on the following third-party software components. All original Lamina code is licensed under the Mozilla Public License 2.0 (`MPL-2.0`, see [LICENSE](LICENSE)).

---

## 1. Vendored / Bundled Components

### Valve OpenVR SDK

- **Location in repository**: `vendor/openvr/` (`openvr_api.dll`, `openvr.h`, `openvr_api.cs`, `OpenVRBindings.csproj`)
- **Upstream commit**: `0924064316de3effbcd1acf1e309182a2deb1c05` (see `vendor/openvr/VERSION`)
- **Packaging**: Compiled into `OpenVRBindings.dll` and bundled inside the `KLab.Lamina` NuGet package.
- **Copyright**: Copyright (c) 2015, Valve Corporation. All rights reserved.
- **License**: BSD-3-Clause (full text in [`vendor/openvr/LICENSE`](vendor/openvr/LICENSE))
- **Source**: <https://github.com/ValveSoftware/openvr>

---

## 2. Runtime NuGet Package Dependencies

The following packages are referenced by `KLab.Lamina.D2D` (`src/KLab.Lamina.D2D/KLab.Lamina.D2D.csproj`). `KLab.Lamina.Abstractions` and `KLab.Lamina.Ui` have no external NuGet dependencies beyond the .NET 10 Base Class Library.

| Package | Version | License | Project / Upstream |
| --- | --- | --- | --- |
| `Vortice.Direct3D11` | `3.8.3` | MIT | [Vortice.Windows](https://github.com/amerkoleci/Vortice.Windows) (Amer Koleci and Contributors) |
| `Vortice.DXGI` | `3.8.3` | MIT | [Vortice.Windows](https://github.com/amerkoleci/Vortice.Windows) (Amer Koleci and Contributors) |
| `Vortice.Direct2D1` | `3.8.3` | MIT | [Vortice.Windows](https://github.com/amerkoleci/Vortice.Windows) (Amer Koleci and Contributors) |

---

## 3. Test-Only NuGet Package Dependencies

The following packages are referenced only by `tests/KLab.Lamina.Tests/KLab.Lamina.Tests.csproj` and are **not** redistributed in published Lamina NuGet packages:

| Package | Version | License | Project / Upstream |
| --- | --- | --- | --- |
| `Microsoft.NET.Test.Sdk` | `17.14.1` | MIT | [Microsoft VSTest](https://github.com/microsoft/vstest) |
| `xunit` | `2.9.3` | Apache-2.0 | [xUnit.net](https://github.com/xunit/xunit) |
| `xunit.runner.visualstudio` | `3.1.4` | Apache-2.0 | [xUnit.net](https://github.com/xunit/xunit) |
