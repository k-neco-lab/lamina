// Copyright (c) K-Lab. Licensed under the MPL-2.0 License.

using System.Numerics;
using Valve.VR;
using Xunit;

namespace KLab.Lamina.Tests;

public sealed class VrOverlayBackendTests
{
    private sealed class RecordingOverlayDriver : IVrOverlayDriver
    {
        private ulong nextHandle = 1;
        public int TexelAspectCalls { get; private set; }
        public float LastTexelAspect { get; private set; }
        public int TextureBoundsCalls { get; private set; }
        public VRTextureBounds_t LastTextureBounds { get; private set; }
        public int TextureSubmitCalls { get; private set; }
        public Texture_t LastTexture { get; private set; }
        public int AbsoluteTransformCalls { get; private set; }
        public int TrackedDeviceRelativeTransformCalls { get; private set; }
        public uint LastTrackedDeviceIndex { get; private set; }

        public bool IsAvailable => true;

        public EVROverlayError CreateOverlay(string key, string name, out ulong handle)
        {
            handle = nextHandle++;
            return EVROverlayError.None;
        }

        public EVROverlayError DestroyOverlay(ulong handle) => EVROverlayError.None;
        public EVROverlayError ShowOverlay(ulong handle) => EVROverlayError.None;
        public EVROverlayError HideOverlay(ulong handle) => EVROverlayError.None;
        public EVROverlayError SetOverlaySortOrder(ulong handle, uint sortOrder) => EVROverlayError.None;
        public EVROverlayError SetOverlayAlpha(ulong handle, float alpha) => EVROverlayError.None;
        public EVROverlayError SetOverlayWidthInMeters(ulong handle, float widthMeters) => EVROverlayError.None;
        public EVROverlayError SetOverlayCurvature(ulong handle, float curvature) => EVROverlayError.None;

        public EVROverlayError SetOverlayTransformAbsolute(ulong handle, ETrackingUniverseOrigin origin, in HmdMatrix34_t transform)
        {
            AbsoluteTransformCalls++;
            return EVROverlayError.None;
        }

        public EVROverlayError SetOverlayTransformTrackedDeviceRelative(ulong handle, uint deviceIndex, in HmdMatrix34_t transform)
        {
            TrackedDeviceRelativeTransformCalls++;
            LastTrackedDeviceIndex = deviceIndex;
            return EVROverlayError.None;
        }

        public EVROverlayError SetOverlayMouseScale(ulong handle, in HmdVector2_t scale) => EVROverlayError.None;

        public EVROverlayError SetOverlayTexelAspect(ulong handle, float aspect)
        {
            TexelAspectCalls++;
            LastTexelAspect = aspect;
            return EVROverlayError.None;
        }

        public EVROverlayError SetOverlayTextureBounds(ulong handle, in VRTextureBounds_t bounds)
        {
            TextureBoundsCalls++;
            LastTextureBounds = bounds;
            return EVROverlayError.None;
        }

        public EVROverlayError SetOverlayTexture(ulong handle, in Texture_t texture)
        {
            TextureSubmitCalls++;
            LastTexture = texture;
            return EVROverlayError.None;
        }

        public bool ComputeOverlayIntersection(ulong handle, in VROverlayIntersectionParams_t parameters, out VROverlayIntersectionResults_t results)
        {
            results = default;
            return false;
        }
    }

    [Fact]
    public void ComputeTexelAspect_MatchesContentAndTextureRatios_AndClampsBounds()
    {
        Assert.Equal(1f, VrOverlayBackend.ComputeTexelAspect(16f / 9f, 1920, 1080), precision: 4);
        Assert.Equal(2f, VrOverlayBackend.ComputeTexelAspect(16f / 9f, 960, 1080), precision: 4);
        Assert.Equal(0.5f, VrOverlayBackend.ComputeTexelAspect(1f, 1000, 500), precision: 4);
        Assert.Equal(0.05f, VrOverlayBackend.ComputeTexelAspect(0.01f, 1000, 100), precision: 4);
        Assert.Equal(20f, VrOverlayBackend.ComputeTexelAspect(100f, 100, 1000), precision: 4);
        Assert.Equal(1f, VrOverlayBackend.ComputeTexelAspect(float.NaN, 1920, 1080));
        Assert.Equal(1f, VrOverlayBackend.ComputeTexelAspect(1.5f, 0, 1080));
    }

    [Fact]
    public void VrOverlayBackend_SyncsTexelAspect_CropBounds_TrackedRelative_AndForceSubmitColorSpace()
    {
        var driver = new RecordingOverlayDriver();
        using var backend = new VrOverlayBackend(driver, keyPrefix: "test");
        backend.EnsureOverlay("main");

        Assert.Equal(1, driver.TexelAspectCalls);
        Assert.Equal(1f, driver.LastTexelAspect);

        // Set pixel size and content aspect -> texel aspect updates automatically and deduplicates.
        backend.SetPixelSize("main", 640, 360);
        backend.SetContentAspect("main", 9f / 16f);
        Assert.Equal(2, driver.TexelAspectCalls);
        Assert.Equal((9f / 16f) * 360f / 640f, driver.LastTexelAspect, precision: 4);

        backend.SetContentAspect("main", 9f / 16f);
        Assert.Equal(2, driver.TexelAspectCalls);

        // Changing pixel size re-evaluates texel aspect against the locked content aspect.
        backend.SetPixelSize("main", 360, 640);
        Assert.Equal(3, driver.TexelAspectCalls);
        Assert.Equal(1f, driver.LastTexelAspect, precision: 4);

        // Texture bounds clamp & dedup.
        backend.SetTextureBounds("main", 0.1f, 0.9f, 0.2f, 0.8f);
        Assert.Equal(2, driver.TextureBoundsCalls); // 1 default + 1 custom
        Assert.Equal(0.1f, driver.LastTextureBounds.uMin, precision: 5);
        Assert.Equal(0.9f, driver.LastTextureBounds.uMax, precision: 5);
        backend.SetTextureBounds("main", 0.1f, 0.9f, 0.2f, 0.8f);
        Assert.Equal(2, driver.TextureBoundsCalls);

        // Absolute <-> tracked-device-relative mode switch submits even when Matrix4x4 is identical.
        backend.SetTransform("main", Matrix4x4.Identity);
        Assert.Equal(1, driver.AbsoluteTransformCalls);
        backend.SetTransformTrackedDeviceRelative("main", 0, Matrix4x4.Identity);
        Assert.Equal(1, driver.TrackedDeviceRelativeTransformCalls);
        Assert.Equal(0u, driver.LastTrackedDeviceIndex);
        backend.SetTransformTrackedDeviceRelative("main", 0, Matrix4x4.Identity);
        Assert.Equal(1, driver.TrackedDeviceRelativeTransformCalls);
        backend.SetTransform("main", Matrix4x4.Identity);
        Assert.Equal(2, driver.AbsoluteTransformCalls);

        // Force submit and color-space preservation across hide -> show.
        backend.SubmitD3D11Texture("main", (nint)0x1234, EColorSpace.Linear);
        Assert.Equal(1, driver.TextureSubmitCalls);
        Assert.Equal(EColorSpace.Linear, driver.LastTexture.eColorSpace);

        backend.SubmitD3D11Texture("main", (nint)0x1234, EColorSpace.Linear, forceSubmit: false);
        Assert.Equal(1, driver.TextureSubmitCalls);

        backend.SubmitD3D11Texture("main", (nint)0x1234, EColorSpace.Linear, forceSubmit: true);
        Assert.Equal(2, driver.TextureSubmitCalls);

        backend.SetVisible("main", true);
        backend.SetVisible("main", false);
        backend.SetVisible("main", true);
        Assert.Equal(3, driver.TextureSubmitCalls);
        Assert.Equal(EColorSpace.Linear, driver.LastTexture.eColorSpace);
    }
}
