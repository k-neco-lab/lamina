// Copyright (c) K-Lab. Licensed under the MPL-2.0 License.

using System.Numerics;

namespace KLab.Lamina.Ui;

public enum GridUnit
{
    Fixed,
    Auto,
    Star,
}

public readonly record struct GridLength(GridUnit Unit, float Value)
{
    public static GridLength Pixels(float value) => new(GridUnit.Fixed, value);
    public static GridLength Auto => new(GridUnit.Auto, 0);
    public static GridLength Star(float weight = 1) => new(GridUnit.Star, weight);
}

public sealed class Grid : ContainerControl
{
    private readonly Dictionary<Control, (int Row, int Column)> cells = new();
    private float[] columnSizes = Array.Empty<float>();
    private float[] rowSizes = Array.Empty<float>();

    public List<GridLength> Columns { get; } = new() { GridLength.Star() };
    public List<GridLength> Rows { get; } = new() { GridLength.Star() };

    public void Add(Control child, int row, int column)
    {
        cells[child] = (row, column);
        Add(child);
    }

    protected override Vector2 MeasureContent(Vector2 available, ITextMeasurer measurer)
    {
        if (columnSizes.Length != Columns.Count)
        {
            columnSizes = new float[Columns.Count];
        }
        if (rowSizes.Length != Rows.Count)
        {
            rowSizes = new float[Rows.Count];
        }
        // Pass 1: fixed tracks, and auto tracks sized by their children measured without limit.
        for (int i = 0; i < Columns.Count; i++)
        {
            columnSizes[i] = Columns[i].Unit == GridUnit.Fixed ? Columns[i].Value : 0;
        }
        for (int i = 0; i < Rows.Count; i++)
        {
            rowSizes[i] = Rows[i].Unit == GridUnit.Fixed ? Rows[i].Value : 0;
        }
        var items = Items;
        for (int i = 0; i < items.Count; i++)
        {
            var child = items[i];
            if (!child.Visible)
            {
                continue;
            }
            var (row, column) = CellOf(child);
            bool autoColumn = Columns[column].Unit == GridUnit.Auto;
            bool autoRow = Rows[row].Unit == GridUnit.Auto;
            if (!autoColumn && !autoRow)
            {
                continue;
            }
            var probe = new Vector2(
                autoColumn ? float.PositiveInfinity : columnSizes[column],
                autoRow ? float.PositiveInfinity : rowSizes[row]);
            var size = child.Measure(probe, measurer);
            if (autoColumn)
            {
                columnSizes[column] = MathF.Max(columnSizes[column], size.X);
            }
            if (autoRow)
            {
                rowSizes[row] = MathF.Max(rowSizes[row], size.Y);
            }
        }
        DistributeStars(Columns, columnSizes, available.X);
        DistributeStars(Rows, rowSizes, available.Y);
        // Pass 2: measure every child at its final cell size so wrapped/ellipsized content sees its real width.
        for (int i = 0; i < items.Count; i++)
        {
            var child = items[i];
            if (!child.Visible)
            {
                continue;
            }
            var (row, column) = CellOf(child);
            child.Measure(new Vector2(columnSizes[column], rowSizes[row]), measurer);
        }
        return new Vector2(Sum(columnSizes, columnSizes.Length), Sum(rowSizes, rowSizes.Length));
    }

    protected override void ArrangeContent(Vector2 size)
    {
        // Star tracks re-resolve against the final size; fixed and auto stay as measured.
        DistributeStars(Columns, columnSizes, size.X);
        DistributeStars(Rows, rowSizes, size.Y);
        var items = Items;
        for (int i = 0; i < items.Count; i++)
        {
            var child = items[i];
            if (!child.Visible)
            {
                continue;
            }
            var (row, column) = CellOf(child);
            child.Arrange(new Rect(
                Sum(columnSizes, column),
                Sum(rowSizes, row),
                columnSizes[column],
                rowSizes[row]));
        }
    }

    private (int Row, int Column) CellOf(Control child)
    {
        var (row, column) = cells.TryGetValue(child, out var cell) ? cell : (0, 0);
        return (Math.Clamp(row, 0, Rows.Count - 1), Math.Clamp(column, 0, Columns.Count - 1));
    }

    private static float Sum(float[] values, int count)
    {
        float total = 0;
        for (int i = 0; i < count; i++)
        {
            total += values[i];
        }
        return total;
    }

    private static void DistributeStars(List<GridLength> definitions, float[] sizes, float available)
    {
        float totalWeight = 0;
        for (int i = 0; i < definitions.Count; i++)
        {
            if (definitions[i].Unit == GridUnit.Star)
            {
                totalWeight += definitions[i].Value;
            }
        }
        if (totalWeight <= 0 || float.IsInfinity(available))
        {
            return;
        }
        float used = 0;
        for (int i = 0; i < sizes.Length; i++)
        {
            if (definitions[i].Unit != GridUnit.Star)
            {
                used += sizes[i];
            }
        }
        float remaining = MathF.Max(0, available - used);
        for (int i = 0; i < sizes.Length; i++)
        {
            if (definitions[i].Unit == GridUnit.Star)
            {
                sizes[i] = remaining * definitions[i].Value / totalWeight;
            }
        }
    }
}
