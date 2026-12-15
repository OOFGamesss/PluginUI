using System;
using System.Numerics;
using Dalamud.Bindings.ImGui;
using PluginUI.Drawing;
using PluginUI.Fonts;
using PluginUI.Layout;
using PluginUI.Theme;

namespace PluginUI.Components;

public static class UiStat
{
    private const float LabelGap = 14f;

    public static void Draw(string value, string label)
    {
        var valueSize = Measure(value, TextSize.Large);
        var labelSize = Measure(label, TextSize.Small);
        var gap = Scaled.Px(LabelGap);
        var height = MathF.Max(valueSize.Y, labelSize.Y);
        var available = MathF.Max(ImGui.GetContentRegionAvail().X, 1f);
        var width = MathF.Min(valueSize.X + gap + labelSize.X, available);
        var offset = CentringOffset(height);

        ImGui.Dummy(new Vector2(width, height + offset));
        RecordOffset(offset);

        var min = ImGui.GetItemRectMin() + new Vector2(0f, offset);
        var labelLeft = min.X + valueSize.X + gap;
        var labelTop = min.Y + ((height - labelSize.Y) * 0.5f);

        using (UiFonts.Push(TextSize.Large))
            Paint.Text(min, Palette.Get(PaletteColour.TextPrimary), value);

        using (UiFonts.Push(TextSize.Small))
            Paint.FittedText(new Vector2(labelLeft, labelTop), Palette.Get(PaletteColour.TextMuted), label, min.X + available - labelLeft);
    }

    private static float CentringOffset(float height)
    {
        var column = ColumnState.Current;
        var startsColumn = ImGui.GetCursorScreenPos().Y <= column.Top;
        if (!startsColumn)
            return 0f;

        var spare = column.RowHeight - height;
        if (spare <= 0f)
            return 0f;

        return MathF.Floor(spare * 0.5f);
    }

    private static void RecordOffset(float offset)
    {
        if (offset <= 0f)
            return;

        var column = ColumnState.Current;
        ColumnState.Current = column with { AddedHeight = column.AddedHeight + offset };
    }

    private static Vector2 Measure(string text, TextSize size)
    {
        using var font = UiFonts.Push(size);
        return ImGui.CalcTextSize(text);
    }
}
