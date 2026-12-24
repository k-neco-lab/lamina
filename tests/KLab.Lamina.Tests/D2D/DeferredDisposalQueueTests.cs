// Copyright (c) K-Lab. Licensed under the MPL-2.0 License.

using KLab.Lamina.D2D;
using Xunit;

namespace KLab.Lamina.Tests;

public sealed class DeferredDisposalQueueTests
{
    private sealed class TrackedResource : IDisposable
    {
        public int RetiredAtFrame { get; }
        public int DisposeCount { get; private set; }
        public bool IsDisposed => DisposeCount > 0;

        public TrackedResource(int retiredAtFrame)
        {
            RetiredAtFrame = retiredAtFrame;
        }

        public void Dispose() => DisposeCount++;
    }

    [Fact]
    public void Consecutive20FrameRetirement_NeverDisposesBefore3Frames_ReleasesAt3Frames_AndDrainsOnDispose()
    {
        const int deferredFrames = SharedTextureSwapChain.DefaultDeferredRetirementFrames;
        Assert.True(deferredFrames >= 3);

        var queue = new DeferredDisposalQueue<TrackedResource>(deferredFrames);
        var retiredPerFrame = new List<(TrackedResource Front, TrackedResource Back)>();

        for (int frame = 0; frame < 20; frame++)
        {
            var front = new TrackedResource(frame);
            var back = new TrackedResource(frame);
            queue.Enqueue(front);
            queue.Enqueue(back);
            retiredPerFrame.Add((front, back));

            // Advance one frame after this resize.
            queue.AdvanceFrame();
            int completedFrames = frame + 1;

            for (int k = 0; k <= frame; k++)
            {
                int elapsed = completedFrames - k;
                var (f, b) = retiredPerFrame[k];
                if (elapsed < deferredFrames)
                {
                    Assert.False(f.IsDisposed, $"Frame {k} front texture was disposed prematurely after {elapsed} frame(s).");
                    Assert.False(b.IsDisposed, $"Frame {k} back texture was disposed prematurely after {elapsed} frame(s).");
                }
                else
                {
                    Assert.Equal(1, f.DisposeCount);
                    Assert.Equal(1, b.DisposeCount);
                }
            }
        }

        // The last (deferredFrames - 1) resize batches must still be alive in the queue.
        Assert.Equal((deferredFrames - 1) * 2, queue.Count);
        Assert.True(queue.HasPending);

        // Disposing the queue must release every remaining resource exactly once.
        queue.Dispose();
        Assert.Equal(0, queue.Count);
        Assert.False(queue.HasPending);

        foreach (var (f, b) in retiredPerFrame)
        {
            Assert.Equal(1, f.DisposeCount);
            Assert.Equal(1, b.DisposeCount);
        }
    }
}
