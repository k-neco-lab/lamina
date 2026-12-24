// Copyright (c) K-Lab. Licensed under the MPL-2.0 License.

using Valve.VR;

namespace KLab.Lamina;

/// <summary>
/// Zero-allocation per-hand OpenVR active action-set router for overlay modal-block input isolation.
/// Keeps a passive observation action set always active and activates a high-priority modal-block action set
/// independently per hand via <c>ulRestrictedToDevice</c> so an uncaptured hand remains 100% transparent to
/// background VR applications (e.g. games / social VR).
/// </summary>
public sealed class VrModalActionSetRouter
{
    /// <summary>
    /// Default overlay global override priority (<c>0x01000002</c>), strictly above
    /// <c>k_nActionSetOverlayGlobalPriorityMin</c> (<c>0x01000000</c>) and common third-party overlays at <c>+1</c>.
    /// </summary>
    public const int DefaultModalBlockPriority = 0x01000002;

    private readonly VRActiveActionSet_t[][] activeSetCache = new VRActiveActionSet_t[4][];

    public VrModalActionSetRouter(
        ulong passiveActionSet,
        ulong modalBlockActionSet,
        ulong leftHandPath,
        ulong rightHandPath,
        int modalBlockPriority = DefaultModalBlockPriority)
    {
        ModalBlockPriority = modalBlockPriority;
        activeSetCache[0] = BuildActiveSets(passiveActionSet, modalBlockActionSet, leftHandPath, rightHandPath, false, false, modalBlockPriority);
        activeSetCache[1] = BuildActiveSets(passiveActionSet, modalBlockActionSet, leftHandPath, rightHandPath, true, false, modalBlockPriority);
        activeSetCache[2] = BuildActiveSets(passiveActionSet, modalBlockActionSet, leftHandPath, rightHandPath, false, true, modalBlockPriority);
        activeSetCache[3] = BuildActiveSets(passiveActionSet, modalBlockActionSet, leftHandPath, rightHandPath, true, true, modalBlockPriority);
    }

    public int ModalBlockPriority { get; }

    /// <summary>
    /// Returns the pre-allocated <see cref="VRActiveActionSet_t"/> array for the requested per-hand capture state
    /// with zero per-frame heap allocation.
    /// </summary>
    public VRActiveActionSet_t[] GetActiveSets(bool captureLeft, bool captureRight) =>
        activeSetCache[GetMask(captureLeft, captureRight)];

    /// <summary>
    /// Encodes the per-hand capture flags into a 2-bit index (<c>0..3</c>).
    /// </summary>
    public static int GetMask(bool captureLeft, bool captureRight) =>
        (captureLeft ? 1 : 0) | (captureRight ? 2 : 0);

    /// <summary>
    /// Builds a fresh <see cref="VRActiveActionSet_t"/> array combining the always-on passive action set with
    /// per-hand device-restricted modal-block entries.
    /// </summary>
    public static VRActiveActionSet_t[] BuildActiveSets(
        ulong passiveActionSet,
        ulong modalBlockActionSet,
        ulong leftHandPath,
        ulong rightHandPath,
        bool captureLeft,
        bool captureRight,
        int modalBlockPriority = DefaultModalBlockPriority)
    {
        var observe = new VRActiveActionSet_t { ulActionSet = passiveActionSet };
        if (!captureLeft && !captureRight)
        {
            return [observe];
        }

        if (captureLeft && captureRight)
        {
            return
            [
                observe,
                new VRActiveActionSet_t
                {
                    ulActionSet = modalBlockActionSet,
                    ulRestrictedToDevice = leftHandPath,
                    nPriority = modalBlockPriority,
                },
                new VRActiveActionSet_t
                {
                    ulActionSet = modalBlockActionSet,
                    ulRestrictedToDevice = rightHandPath,
                    nPriority = modalBlockPriority,
                },
            ];
        }

        return
        [
            observe,
            new VRActiveActionSet_t
            {
                ulActionSet = modalBlockActionSet,
                ulRestrictedToDevice = captureLeft ? leftHandPath : rightHandPath,
                nPriority = modalBlockPriority,
            },
        ];
    }

    /// <summary>
    /// Returns true if an OpenVR action or input path touches hand-gesture or pose channels
    /// (<c>*_touch</c>, <c>skeleton_*</c>, or <c>/pose/*</c>) that a modal-block action set must NEVER bind,
    /// so blocking clicks/sticks never disturbs avatar hand gestures or controller pose tracking.
    /// </summary>
    public static bool IsForbiddenModalBlockPath(string? path)
    {
        if (string.IsNullOrWhiteSpace(path))
        {
            return false;
        }

        return path.Contains("_touch", StringComparison.OrdinalIgnoreCase) ||
               path.EndsWith("/touch", StringComparison.OrdinalIgnoreCase) ||
               path.Contains("skeleton_", StringComparison.OrdinalIgnoreCase) ||
               path.Contains("/skeleton/", StringComparison.OrdinalIgnoreCase) ||
               path.Contains("/pose/", StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Validates action names/paths (and optional hardware input paths) belonging to a modal-block action set,
    /// returning every path that violates the no-<c>*_touch</c> / no-<c>skeleton_*</c> / no-<c>/pose/*</c> rule.
    /// </summary>
    public static IReadOnlyList<string> ValidateModalBlockPaths(
        IEnumerable<string> actionPaths,
        IEnumerable<string>? inputPaths = null)
    {
        ArgumentNullException.ThrowIfNull(actionPaths);

        List<string>? violations = null;
        foreach (string path in actionPaths)
        {
            if (IsForbiddenModalBlockPath(path))
            {
                violations ??= new List<string>();
                violations.Add(path);
            }
        }

        if (inputPaths is not null)
        {
            foreach (string path in inputPaths)
            {
                if (IsForbiddenModalBlockPath(path))
                {
                    violations ??= new List<string>();
                    violations.Add(path);
                }
            }
        }

        return violations is not null ? violations : Array.Empty<string>();
    }
}

/// <summary>
/// Throttled and event-invalidated cache for SteamVR's <c>steamvr.globalActionSetPriority</c> setting so
/// 90 Hz controller input loops never poll <c>OpenVR.Settings.GetBool</c> across processes every frame.
/// </summary>
public sealed class VrOverrideAvailabilityCache
{
    public const long DefaultPollIntervalMs = 5000;

    private readonly long intervalMs;
    private long nextRefreshMs;
    private bool initialized;
    private bool invalidated;

    public VrOverrideAvailabilityCache(long intervalMs = DefaultPollIntervalMs)
    {
        this.intervalMs = Math.Max(100, intervalMs);
    }

    public bool Value { get; private set; }

    public void Set(bool value, long nowMs)
    {
        Value = value;
        initialized = true;
        invalidated = false;
        nextRefreshMs = nowMs + intervalMs;
    }

    public void Invalidate()
    {
        invalidated = true;
    }

    public bool RefreshIfDue(long nowMs, Func<(bool Value, EVRSettingsError Error)> read)
    {
        ArgumentNullException.ThrowIfNull(read);

        if (initialized && !invalidated && nowMs < nextRefreshMs)
        {
            return Value;
        }

        var current = read();
        Value = current.Error == EVRSettingsError.None && current.Value;
        initialized = true;
        invalidated = false;
        nextRefreshMs = nowMs + intervalMs;
        return Value;
    }
}
