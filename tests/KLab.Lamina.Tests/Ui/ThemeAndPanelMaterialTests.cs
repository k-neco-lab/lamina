// Copyright (c) K-Lab. Licensed under the MPL-2.0 License.

using System.Numerics;
using KLab.Lamina.Ui;
using Xunit;

namespace KLab.Lamina.Tests;

public sealed class ThemeAndPanelMaterialTests
{
    private sealed class GradientRecordingDrawContext : IDrawContext
    {
        private readonly FakeTextMeasurer measurer = new();

        public List<(Rect Rect, float Radius, Color Color)> SolidFills { get; } = new();
        public List<(Rect Rect, float Radius, Color Top, Color Bottom)> GradientFills { get; } = new();
        public List<(Rect Rect, float Radius, Color Color, float Width)> Strokes { get; } = new();

        public Vector2 MeasureText(string text, TextStyle style, float maxWidth = float.PositiveInfinity) =>
            measurer.MeasureText(text, style, maxWidth);

        public void Clear(Color color) { }

        public void FillRoundedRect(Rect rect, float radius, Color color) =>
            SolidFills.Add((rect, radius, color));

        public void FillLinearGradientRoundedRect(Rect rect, float radius, Color topColor, Color bottomColor) =>
            GradientFills.Add((rect, radius, topColor, bottomColor));

        public void StrokeRoundedRect(Rect rect, float radius, Color color, float width) =>
            Strokes.Add((rect, radius, color, width));

        public void FillPath(VectorPath path, Color color) { }
        public void StrokePath(VectorPath path, Color color, float width) { }
        public void DrawText(string text, Rect box, TextStyle style) { }
        public void DrawImage(ITextureHandle texture, Rect destination, float opacity = 1) { }
        public void PushClip(Rect rect, float radius = 0) { }
        public void PopClip() { }
        public void PushTransform(Matrix3x2 transform) { }
        public void PopTransform() { }
        public void PushOpacity(float opacity) { }
        public void PopOpacity() { }
    }

    [Fact]
    public void ThemeDefault_UsesTranslucentFrostedCharcoalPaletteAndRadii()
    {
        var theme = Theme.Default;
        Assert.Equal(Color.Parse("#E014161B"), theme.Panel);
        Assert.Equal(Color.Parse("#EA1C2029"), theme.PanelTopTint);
        Assert.Equal(Color.Parse("#30FFFFFF"), theme.TopHighlight);
        Assert.Equal(Color.Parse("#CC242833"), theme.Control);
        Assert.Equal(Color.Parse("#E63B2C1E"), theme.Hover);
        Assert.Equal(Color.Parse("#F04E3119"), theme.Pressed);
        Assert.Equal(Color.Parse("#22FFFFFF"), theme.Border);
        Assert.Equal(Color.Parse("#FF9D42"), theme.Accent);
        Assert.Equal(18f, theme.PanelRadius);
        Assert.Equal(10f, theme.ControlRadius);
    }

    [Fact]
    public void DefaultInterfaceMethod_FillLinearGradientRoundedRect_FallsBackToSolidFill()
    {
        IDrawContext ctx = new RecordingDrawContext();
        ctx.FillLinearGradientRoundedRect(new Rect(0, 0, 100, 40), 12f, Theme.Default.PanelTopTint, Theme.Default.Panel);
        Assert.Equal(1, ((RecordingDrawContext)ctx).FillRectCount);
    }

    [Fact]
    public void Panel_WithGradientAndTopHighlight_DrawsGradientAndHighlight()
    {
        var panel = new Panel
        {
            Background = Theme.Default.PanelTopTint,
            BackgroundBottom = Theme.Default.Panel,
            TopHighlightColor = Theme.Default.TopHighlight,
            BorderColor = Theme.Default.Border,
            BorderWidth = 1f,
            CornerRadius = 18f,
            Width = 240,
            Height = 120,
        };
        var root = new UiRoot(panel, new FakeTextMeasurer(), new Vector2(240, 120), Theme.Default);
        var ctx = new GradientRecordingDrawContext();
        root.RenderIfDirty(ctx);

        Assert.Single(ctx.GradientFills);
        Assert.Equal(Theme.Default.PanelTopTint, ctx.GradientFills[0].Top);
        Assert.Equal(Theme.Default.Panel, ctx.GradientFills[0].Bottom);
        Assert.Equal(18f, ctx.GradientFills[0].Radius);
        Assert.Contains(ctx.SolidFills, f => f.Color == Theme.Default.TopHighlight);
        Assert.Contains(ctx.Strokes, s => s.Color == Theme.Default.Border && s.Radius == 17.5f);
    }

    [Fact]
    public void FlatRightAnglePanel_DefaultsKeepZeroRadiusAndNoGradientOrHighlight()
    {
        var flatCard = new Panel
        {
            Background = Color.Parse("#1D212A"),
            BorderColor = Color.Parse("#323846"),
            BorderWidth = 1f,
            CornerRadius = 0f,
            Width = 280,
            Height = 200,
        };
        var root = new UiRoot(flatCard, new FakeTextMeasurer(), new Vector2(280, 200), Theme.Default);
        var ctx = new GradientRecordingDrawContext();
        root.RenderIfDirty(ctx);

        Assert.Empty(ctx.GradientFills);
        Assert.Single(ctx.SolidFills);
        Assert.Equal(0f, ctx.SolidFills[0].Radius);
        Assert.Equal(Color.Parse("#1D212A"), ctx.SolidFills[0].Color);
    }
}
