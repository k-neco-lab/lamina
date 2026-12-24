// Copyright (c) K-Lab. Licensed under the MPL-2.0 License.

using KLab.Lamina.Ui;
using Xunit;

namespace KLab.Lamina.Tests;

public sealed class IconCatalogTests
{
    [Fact]
    public void HelpIcon_ResolvesWithoutFallback_IsDistinctFromInfo_AndHasValidGeometry()
    {
        Assert.True(IconCatalog.Contains("help"));
        Assert.Equal("help", IconCatalog.Canonical("help"));
        Assert.Contains("help", IconCatalog.Names);

        var (helpStrokes, helpFills) = IconCatalog.Get("help");
        var (infoStrokes, infoFills) = IconCatalog.Get("info");
        var (unknownStrokes, unknownFills) = IconCatalog.Get("nonexistent-icon-name");

        Assert.NotEmpty(helpStrokes);
        Assert.NotEmpty(helpFills);

        // Unknown icon names still fall back to "info".
        Assert.Equal(Flatten(infoStrokes), Flatten(unknownStrokes));
        Assert.Equal(Flatten(infoFills), Flatten(unknownFills));

        // "help" must not fall back to or duplicate "info".
        Assert.NotEqual(Flatten(infoStrokes), Flatten(helpStrokes));
        Assert.NotEqual(Flatten(infoFills), Flatten(helpFills));

        // Verify all parsed path segments in "help" are finite and within the 20x20 grid.
        foreach (var path in helpStrokes.Concat(helpFills))
        {
            Assert.NotEmpty(path.Segments);
            foreach (var seg in path.Segments)
            {
                if (seg.Verb == PathVerb.Close)
                {
                    continue;
                }
                AssertPointInGrid(seg.P1);
                if (seg.Verb == PathVerb.CubicTo)
                {
                    AssertPointInGrid(seg.P2);
                    AssertPointInGrid(seg.P3);
                }
            }
        }
    }

    private static PathSegment[] Flatten(VectorPath[] paths) =>
        paths.SelectMany(static p => p.Segments).ToArray();

    private static void AssertPointInGrid(System.Numerics.Vector2 p)
    {
        Assert.True(float.IsFinite(p.X) && float.IsFinite(p.Y), $"Non-finite point {p}");
        Assert.InRange(p.X, 0f, IconCatalog.GridSize);
        Assert.InRange(p.Y, 0f, IconCatalog.GridSize);
    }
}
