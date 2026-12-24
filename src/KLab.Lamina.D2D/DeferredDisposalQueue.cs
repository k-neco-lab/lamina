// Copyright (c) K-Lab. Licensed under the MPL-2.0 License.

namespace KLab.Lamina.D2D;

/// <summary>
/// Frame-counted deferred disposal queue for GPU resources that an external compositor may still be sampling.
/// An item enqueued at frame <c>N</c> is guaranteed not to be disposed until at least <see cref="DeferredFrames"/>
/// subsequent <see cref="AdvanceFrame"/> calls have elapsed, or until the queue itself is disposed.
/// </summary>
internal sealed class DeferredDisposalQueue<T> : IDisposable where T : class, IDisposable
{
    private readonly record struct Entry(T Item, long ReleaseAtFrame);

    private readonly Queue<Entry> entries = new();
    private long currentFrame;
    private bool disposed;

    public DeferredDisposalQueue(int deferredFrames)
    {
        if (deferredFrames < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(deferredFrames), "Deferred frame count must be at least 1.");
        }

        DeferredFrames = deferredFrames;
    }

    public int DeferredFrames { get; }
    public int Count => entries.Count;
    public bool HasPending => entries.Count > 0;

    public void Enqueue(T item)
    {
        ObjectDisposedException.ThrowIf(disposed, this);
        ArgumentNullException.ThrowIfNull(item);
        entries.Enqueue(new Entry(item, currentFrame + DeferredFrames));
    }

    public int AdvanceFrame()
    {
        if (disposed)
        {
            return 0;
        }

        currentFrame++;
        int released = 0;
        while (entries.Count > 0 && entries.Peek().ReleaseAtFrame <= currentFrame)
        {
            var entry = entries.Dequeue();
            entry.Item.Dispose();
            released++;
        }

        return released;
    }

    public void Dispose()
    {
        if (disposed)
        {
            return;
        }

        disposed = true;
        while (entries.Count > 0)
        {
            entries.Dequeue().Item.Dispose();
        }
    }
}
