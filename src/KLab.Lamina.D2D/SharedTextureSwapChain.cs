// Copyright (c) K-Lab. Licensed under the MPL-2.0 License.

using Vortice.Direct3D11;

namespace KLab.Lamina.D2D;

/// <summary>
/// Double-buffered cross-process shared D3D11 texture swap chain for VR overlay panels.
/// Drawing targets <see cref="BackTexture"/>; after GPU flush, <see cref="Swap"/> atomically promotes it to
/// <see cref="FrontTexture"/> while deferring disposal of resized textures for at least
/// <see cref="DefaultDeferredRetirementFrames"/> subsequent frames via <see cref="RetireDeferred"/>.
/// </summary>
public sealed class SharedTextureSwapChain : IDisposable
{
    public const int DefaultDeferredRetirementFrames = 3;

    private readonly VrD3D11Device device;
    private readonly DeferredDisposalQueue<ID3D11Texture2D> retiredTextures;
    private ID3D11Texture2D frontTexture;
    private ID3D11Texture2D backTexture;
    private nint frontSharedHandle;
    private nint backSharedHandle;
    private bool disposed;

    public SharedTextureSwapChain(VrD3D11Device device, int width, int height)
        : this(device, width, height, DefaultDeferredRetirementFrames)
    {
    }

    public SharedTextureSwapChain(VrD3D11Device device, int width, int height, int deferredRetirementFrames)
    {
        ArgumentNullException.ThrowIfNull(device);
        if (width <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(width), "Width must be positive.");
        }
        if (height <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(height), "Height must be positive.");
        }
        if (deferredRetirementFrames < DefaultDeferredRetirementFrames)
        {
            throw new ArgumentOutOfRangeException(
                nameof(deferredRetirementFrames),
                $"Deferred retirement frames must be at least {DefaultDeferredRetirementFrames}.");
        }

        this.device = device;
        retiredTextures = new DeferredDisposalQueue<ID3D11Texture2D>(deferredRetirementFrames);
        Width = width;
        Height = height;
        frontTexture = device.CreateSharedPanelTexture(width, height);
        try
        {
            backTexture = device.CreateSharedPanelTexture(width, height);
            frontSharedHandle = VrD3D11Device.GetSharedHandle(frontTexture);
            backSharedHandle = VrD3D11Device.GetSharedHandle(backTexture);
        }
        catch
        {
            frontTexture.Dispose();
            throw;
        }
    }

    public int Width { get; private set; }
    public int Height { get; private set; }
    public long SwapCount { get; private set; }
    public int DeferredRetirementFrames => retiredTextures.DeferredFrames;
    public int DeferredRetirementCount => retiredTextures.Count;
    public bool HasDeferredRetirement => retiredTextures.HasPending;

    public ID3D11Texture2D FrontTexture
    {
        get
        {
            ObjectDisposedException.ThrowIf(disposed, this);
            return frontTexture;
        }
    }

    public ID3D11Texture2D BackTexture
    {
        get
        {
            ObjectDisposedException.ThrowIf(disposed, this);
            return backTexture;
        }
    }

    public nint FrontNativePointer => FrontTexture.NativePointer;
    public nint BackNativePointer => BackTexture.NativePointer;
    public nint FrontSharedHandle
    {
        get
        {
            ObjectDisposedException.ThrowIf(disposed, this);
            return frontSharedHandle;
        }
    }

    public nint BackSharedHandle
    {
        get
        {
            ObjectDisposedException.ThrowIf(disposed, this);
            return backSharedHandle;
        }
    }

    /// <summary>
    /// Atomically swaps front and back textures after the back buffer has been drawn and flushed.
    /// </summary>
    public void Swap()
    {
        ObjectDisposedException.ThrowIf(disposed, this);
        (frontTexture, backTexture) = (backTexture, frontTexture);
        (frontSharedHandle, backSharedHandle) = (backSharedHandle, frontSharedHandle);
        SwapCount++;
    }

    /// <summary>
    /// Recreates both shared textures at the new size. The previous shared textures are queued for deferred retirement
    /// so external compositors sampling them finish safely across at least <see cref="DeferredRetirementFrames"/> frames.
    /// </summary>
    public bool Resize(int width, int height)
    {
        ObjectDisposedException.ThrowIf(disposed, this);
        if (width <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(width), "Width must be positive.");
        }
        if (height <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(height), "Height must be positive.");
        }

        if (width == Width && height == Height)
        {
            return false;
        }

        var nextFront = device.CreateSharedPanelTexture(width, height);
        ID3D11Texture2D nextBack;
        nint nextFrontHandle;
        nint nextBackHandle;
        try
        {
            nextBack = device.CreateSharedPanelTexture(width, height);
            nextFrontHandle = VrD3D11Device.GetSharedHandle(nextFront);
            nextBackHandle = VrD3D11Device.GetSharedHandle(nextBack);
        }
        catch
        {
            nextFront.Dispose();
            throw;
        }

        retiredTextures.Enqueue(frontTexture);
        retiredTextures.Enqueue(backTexture);

        frontTexture = nextFront;
        backTexture = nextBack;
        frontSharedHandle = nextFrontHandle;
        backSharedHandle = nextBackHandle;
        Width = width;
        Height = height;
        return true;
    }

    /// <summary>
    /// Advances the deferred-retirement frame counter by one frame and disposes any retired textures
    /// that have waited at least <see cref="DeferredRetirementFrames"/> frames.
    /// </summary>
    public void RetireDeferred()
    {
        if (disposed)
        {
            return;
        }

        retiredTextures.AdvanceFrame();
    }

    public void Dispose()
    {
        if (disposed)
        {
            return;
        }
        disposed = true;
        retiredTextures.Dispose();
        frontTexture.Dispose();
        backTexture.Dispose();
    }
}
