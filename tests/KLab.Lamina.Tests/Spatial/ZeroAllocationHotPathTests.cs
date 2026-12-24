// Copyright (c) K-Lab. Licensed under the MPL-2.0 License.

using System.Numerics;
using KLab.Lamina.D2D;
using KLab.Lamina.Ui;
using Xunit;
using Orientation = KLab.Lamina.Ui.Orientation;

namespace KLab.Lamina.Tests;

public sealed class ZeroAllocationHotPathTests
{
    [Fact]
    public void SpatialHitArbiter_ResolveRay_AllocatesZeroBytesInSteadyState()
    {
        var arbiter = new SpatialHitArbiter();
        var targets = new List<SpatialPanelTarget>
        {
            new("panel-back", Matrix4x4.CreateTranslation(0f, 0f, -2.0f), 1.0f, 0.6f, SortOrder: 100),
            new("panel-front", Matrix4x4.CreateTranslation(0f, 0f, -1.5f), 0.5f, 0.3f, SortOrder: 200),
        };
        var ray = VrRay.FromPose(Matrix4x4.Identity);

        // Warmup
        for (int i = 0; i < 10; i++)
        {
            var hit = arbiter.ResolveRay(ray, targets);
            Assert.NotNull(hit);
            Assert.Equal("panel-front", hit!.Value.PanelId);
        }

        long before = GC.GetAllocatedBytesForCurrentThread();
        for (int i = 0; i < 500; i++)
        {
            var hit = arbiter.ResolveRay(ray, targets);
            Assert.NotNull(hit);
        }
        long allocated = GC.GetAllocatedBytesForCurrentThread() - before;
        Assert.Equal(0, allocated);
    }

    [Fact]
    public void UiControlTree_HitTestAndLayout_AllocateZeroBytesInSteadyState()
    {
        var draw = new RecordingDrawContext();
        var rootPanel = new Panel
        {
            Width = 400,
            Height = 240,
            Padding = new Thickness(12),
        };
        var grid = new Grid();
        grid.Columns.Clear();
        grid.Columns.Add(GridLength.Star(1));
        grid.Columns.Add(GridLength.Star(1));
        grid.Rows.Clear();
        grid.Rows.Add(GridLength.Auto);
        grid.Rows.Add(GridLength.Star(1));

        var stack = new Stack { Orientation = Orientation.Horizontal, Spacing = 8 };
        var buttonA = new Button { Width = 120, Height = 40 };
        var buttonB = new Button { Width = 120, Height = 40 };
        stack.Add(buttonA);
        stack.Add(buttonB);
        grid.Add(stack, 0, 0);
        rootPanel.Add(grid);

        var uiRoot = new UiRoot(rootPanel, draw, new Vector2(400, 240));
        uiRoot.Layout();

        var hitPoint = new Vector2(60, 30);
        // Warmup
        for (int i = 0; i < 10; i++)
        {
            Assert.Same(buttonA, uiRoot.Content.HitTest(hitPoint));
            uiRoot.MarkLayout();
            uiRoot.Layout();
        }

        long beforeHit = GC.GetAllocatedBytesForCurrentThread();
        for (int i = 0; i < 500; i++)
        {
            Assert.Same(buttonA, uiRoot.Content.HitTest(hitPoint));
        }
        Assert.Equal(0, GC.GetAllocatedBytesForCurrentThread() - beforeHit);

        long beforeLayout = GC.GetAllocatedBytesForCurrentThread();
        for (int i = 0; i < 200; i++)
        {
            uiRoot.MarkLayout();
            uiRoot.Layout();
        }
        Assert.Equal(0, GC.GetAllocatedBytesForCurrentThread() - beforeLayout);
    }

    [Fact]
    public void VrD3D11Device_IsDeviceRemoved_WalksInnerExceptionChain()
    {
        var removed = new InvalidOperationException("outer",
            new System.Runtime.InteropServices.COMException("removed", VrD3D11Device.DxgiErrorDeviceRemoved));
        var reset = new System.Runtime.InteropServices.COMException("reset", VrD3D11Device.DxgiErrorDeviceReset);
        var unrelated = new InvalidOperationException("normal");

        Assert.True(VrD3D11Device.IsDeviceRemoved(removed));
        Assert.True(VrD3D11Device.IsDeviceRemoved(reset));
        Assert.False(VrD3D11Device.IsDeviceRemoved(unrelated));
        Assert.False(VrD3D11Device.IsDeviceRemoved((Exception?)null));
    }
}
