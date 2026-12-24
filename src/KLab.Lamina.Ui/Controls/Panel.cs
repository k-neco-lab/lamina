// Copyright (c) K-Lab. Licensed under the MPL-2.0 License.

using System.Numerics;

namespace KLab.Lamina.Ui;

// Single-content box: background, rounded corners, border and padding.
public class Panel : ContainerControl
{
    private Color background = Color.Transparent;
    private Color backgroundBottom = Color.Transparent;
    private Color topHighlightColor = Color.Transparent;
    private Color borderColor = Color.Transparent;
    private float borderWidth;
    private float cornerRadius;
    private Thickness padding;

    public Color Background
    {
        get => background;
        set => SetRender(ref background, value);
    }

    public Color BackgroundBottom
    {
        get => backgroundBottom;
        set => SetRender(ref backgroundBottom, value);
    }

    public Color TopHighlightColor
    {
        get => topHighlightColor;
        set => SetRender(ref topHighlightColor, value);
    }

    public Color BorderColor
    {
        get => borderColor;
        set => SetRender(ref borderColor, value);
    }

    public float BorderWidth
    {
        get => borderWidth;
        set => SetRender(ref borderWidth, value);
    }

    public float CornerRadius
    {
        get => cornerRadius;
        set => SetRender(ref cornerRadius, value);
    }

    public Thickness Padding
    {
        get => padding;
        set => SetLayout(ref padding, value);
    }

    protected override Vector2 MeasureContent(Vector2 available, ITextMeasurer measurer)
    {
        var inner = new Vector2(MathF.Max(0, available.X - Padding.Horizontal),
            MathF.Max(0, available.Y - Padding.Vertical));
        var size = Vector2.Zero;
        var items = Items;
        for (int i = 0; i < items.Count; i++)
        {
            size = Vector2.Max(size, items[i].Measure(inner, measurer));
        }
        return size + new Vector2(Padding.Horizontal, Padding.Vertical);
    }

    protected override void ArrangeContent(Vector2 size)
    {
        var slot = new Rect(0, 0, size.X, size.Y).Deflate(Padding);
        var items = Items;
        for (int i = 0; i < items.Count; i++)
        {
            items[i].Arrange(slot);
        }
    }

    protected override void RenderContent(IDrawContext context, Rect area)
    {
        DrawBox(context, area, Background, BackgroundBottom, TopHighlightColor, BorderColor, CornerRadius, BorderWidth);
        RenderChildren(context);
    }

    protected static void DrawBox(
        IDrawContext context, Rect area, Color fill, Color stroke, float radius, float borderWidth) =>
        DrawBox(context, area, fill, Color.Transparent, Color.Transparent, stroke, radius, borderWidth);

    protected static void DrawBox(
        IDrawContext context,
        Rect area,
        Color fill,
        Color fillBottom,
        Color topHighlight,
        Color stroke,
        float radius,
        float borderWidth)
    {
        if (fillBottom.A > 0 && fill.A > 0)
        {
            context.FillLinearGradientRoundedRect(area, radius, fill, fillBottom);
        }
        else if (fill.A > 0)
        {
            context.FillRoundedRect(area, radius, fill);
        }
        if (topHighlight.A > 0 && area.Width > 8f && area.Height > 4f)
        {
            float inset = MathF.Max(borderWidth, MathF.Min(radius * 0.6f, area.Width * 0.25f));
            float hlWidth = area.Width - inset * 2f;
            if (hlWidth > 2f)
            {
                context.FillRoundedRect(new Rect(area.X + inset, area.Y + MathF.Max(0.5f, borderWidth), hlWidth, 1f),
                    0.5f, topHighlight);
            }
        }
        if (borderWidth > 0 && stroke.A > 0)
        {
            // Stroke is centered on the edge, so inset by half the width to stay inside the bounds.
            context.StrokeRoundedRect(area.Inflate(-borderWidth / 2), MathF.Max(0, radius - borderWidth / 2), stroke,
                borderWidth);
        }
    }
}
