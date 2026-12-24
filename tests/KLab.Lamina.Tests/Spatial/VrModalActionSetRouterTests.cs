// Copyright (c) K-Lab. Licensed under the MPL-2.0 License.

using Valve.VR;
using Xunit;

namespace KLab.Lamina.Tests;

public sealed class VrModalActionSetRouterTests
{
    [Fact]
    public void GetActiveSets_IsolatesHandsPerDevice_AndReusesPreallocatedArraysWithZeroAllocation()
    {
        const ulong passive = 10;
        const ulong modal = 20;
        const ulong left = 100;
        const ulong right = 200;

        var router = new VrModalActionSetRouter(passive, modal, left, right);
        Assert.Equal(0x01000002, VrModalActionSetRouter.DefaultModalBlockPriority);
        Assert.Equal(VrModalActionSetRouter.DefaultModalBlockPriority, router.ModalBlockPriority);

        var none = router.GetActiveSets(captureLeft: false, captureRight: false);
        Assert.Single(none);
        Assert.Equal(passive, none[0].ulActionSet);
        Assert.Equal(0UL, none[0].ulRestrictedToDevice);

        var leftOnly = router.GetActiveSets(captureLeft: true, captureRight: false);
        Assert.Equal(2, leftOnly.Length);
        Assert.Equal(passive, leftOnly[0].ulActionSet);
        Assert.Equal(modal, leftOnly[1].ulActionSet);
        Assert.Equal(left, leftOnly[1].ulRestrictedToDevice);
        Assert.Equal(VrModalActionSetRouter.DefaultModalBlockPriority, leftOnly[1].nPriority);

        var rightOnly = router.GetActiveSets(captureLeft: false, captureRight: true);
        Assert.Equal(2, rightOnly.Length);
        Assert.Equal(modal, rightOnly[1].ulActionSet);
        Assert.Equal(right, rightOnly[1].ulRestrictedToDevice);
        Assert.Equal(VrModalActionSetRouter.DefaultModalBlockPriority, rightOnly[1].nPriority);

        var both = router.GetActiveSets(captureLeft: true, captureRight: true);
        Assert.Equal(3, both.Length);
        Assert.Equal(left, both[1].ulRestrictedToDevice);
        Assert.Equal(right, both[2].ulRestrictedToDevice);

        // Reference identity + zero allocation on repeated hot-path calls.
        Assert.Same(none, router.GetActiveSets(false, false));
        Assert.Same(leftOnly, router.GetActiveSets(true, false));
        Assert.Same(rightOnly, router.GetActiveSets(false, true));
        Assert.Same(both, router.GetActiveSets(true, true));

        long before = GC.GetAllocatedBytesForCurrentThread();
        for (int i = 0; i < 1000; i++)
        {
            _ = router.GetActiveSets((i & 1) != 0, (i & 2) != 0);
        }
        long allocated = GC.GetAllocatedBytesForCurrentThread() - before;
        Assert.Equal(0, allocated);
    }

    [Fact]
    public void ValidateModalBlockPaths_AcceptsButtonsAndAnalogs_RejectsTouchSkeletonAndPose()
    {
        var safeActions = new[]
        {
            "/actions/modal_block/in/trigger",
            "/actions/modal_block/in/trigger_pull",
            "/actions/modal_block/in/grip",
            "/actions/modal_block/in/grip_pull",
            "/actions/modal_block/in/scroll",
            "/actions/modal_block/in/secondary",
            "/actions/modal_block/in/right_click",
            "/actions/modal_block/in/middle",
            "/actions/modal_block/in/menu",
            "/actions/modal_block/in/pad",
        };
        var safeInputs = new[]
        {
            "/user/hand/left/input/trigger/click",
            "/user/hand/left/input/trigger/value",
            "/user/hand/left/input/thumbstick/position",
            "/user/hand/left/input/a/click",
        };

        Assert.Empty(VrModalActionSetRouter.ValidateModalBlockPaths(safeActions, safeInputs));

        var unsafeActions = new[]
        {
            "/actions/modal_block/in/trigger",
            "/actions/modal_block/in/trigger_touch",
            "/actions/modal_block/in/skeleton_left",
            "/actions/modal_block/in/aim",
        };
        var unsafeInputs = new[]
        {
            "/user/hand/left/input/a/touch",
            "/user/hand/left/pose/tip",
            "/user/hand/left/input/skeleton/left",
        };

        var violations = VrModalActionSetRouter.ValidateModalBlockPaths(unsafeActions, unsafeInputs);
        Assert.Equal(5, violations.Count);
        Assert.Contains("/actions/modal_block/in/trigger_touch", violations);
        Assert.Contains("/actions/modal_block/in/skeleton_left", violations);
        Assert.Contains("/user/hand/left/input/a/touch", violations);
        Assert.Contains("/user/hand/left/pose/tip", violations);
        Assert.Contains("/user/hand/left/input/skeleton/left", violations);
    }

    [Fact]
    public void VrOverrideAvailabilityCache_ThrottlesPolling_InvalidatesOnEvent_AndFallsBackOnError()
    {
        var cache = new VrOverrideAvailabilityCache(VrOverrideAvailabilityCache.DefaultPollIntervalMs);
        int reads = 0;
        bool settingValue = true;
        var settingError = EVRSettingsError.None;

        (bool, EVRSettingsError) Reader()
        {
            reads++;
            return (settingValue, settingError);
        }

        Assert.True(cache.RefreshIfDue(1000, Reader));
        Assert.Equal(1, reads);

        // Within 5000ms window: no OpenVR IPC call.
        Assert.True(cache.RefreshIfDue(5999, Reader));
        Assert.Equal(1, reads);

        // Past 5000ms window: refreshes.
        settingValue = false;
        Assert.False(cache.RefreshIfDue(6000, Reader));
        Assert.Equal(2, reads);

        // Explicit event invalidation forces immediate refresh on next call.
        settingValue = true;
        cache.Invalidate();
        Assert.True(cache.RefreshIfDue(6100, Reader));
        Assert.Equal(3, reads);

        // OpenVR settings error falls back safely to false.
        settingError = EVRSettingsError.ReadFailed;
        cache.Invalidate();
        Assert.False(cache.RefreshIfDue(6200, Reader));
        Assert.Equal(4, reads);
    }
}
