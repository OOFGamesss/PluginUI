using System.Numerics;
using Dalamud.Bindings.ImGui;
using PluginUI.Drawing;
using PluginUI.Fonts;
using PluginUI.Theme;

namespace PluginUI.Components;

public static class UiBadge
{
    private const float DotSize = 6f;
    private const float DotGap = 8f;
    private const float FullRounding = 100f;

    private const float PageHeight = 31f;
    private const float PagePadding = 14f;

    private const float StatusHeight = 24f;
    private const float StatusPadding = 10f;

    private const float CountHeight = 23f;
    private const float CountPadding = 9f;
    private const float CountRounding = 7f;

    public static void Status(string text, Tone tone)
    {
        using var font = UiFonts.Push(TextSize.Micro);

        var size = MeasureWithDot(text, StatusHeight, StatusPadding);
        ImGui.Dummy(size);
        PaintWithDot(ImGui.GetItemRectMin(), size, text, tone, PaletteColour.SurfaceRaised, StatusPadding);
    }

    public static void Count(string text)
    {
        var size = MeasureCount(text);
        ImGui.Dummy(size);
        PaintCount(ImGui.GetItemRectMin(), size, text);
    }

    internal static Vector2 MeasureStatus(string text)
    {
        using var font = UiFonts.Push(TextSize.Micro);
        return MeasureWithDot(text, StatusHeight, StatusPadding);
    }

    internal static void PaintStatus(Vector2 min, Vector2 size, string text, Tone tone)
    {
        using var font = UiFonts.Push(TextSize.Micro);
        PaintWithDot(min, size, text, tone, PaletteColour.SurfaceRaised, StatusPadding);
    }

    internal static Vector2 MeasureCount(string text)
    {
        using var font = UiFonts.Push(TextSize.Small);
        var width = ImGui.CalcTextSize(text).X + Scaled.Px(CountPadding * 2f);
        return new Vector2(width, Scaled.HeightFor(CountHeight));
    }

    internal static void PaintCount(Vector2 min, Vector2 size, string text)
    {
        using var font = UiFonts.Push(TextSize.Small);
        Paint.Fill(min, min + size, Palette.Get(PaletteColour.SurfaceRaised), CountRounding);
        Paint.CentredText(min + (size * 0.5f), Palette.Get(PaletteColour.TextSecondary), text);
    }

    internal static Vector2 MeasurePage(string text)
    {
        using var font = UiFonts.Push(TextSize.Small);
        return MeasureWithDot(text, PageHeight, PagePadding);
    }

    internal static void PaintPage(Vector2 min, Vector2 size, string text, Tone tone)
    {
        using var font = UiFonts.Push(TextSize.Small);
        PaintWithDot(min, size, text, tone, PaletteColour.SurfaceBadge, PagePadding);
    }

    private static Vector2 MeasureWithDot(string text, float height, float padding)
    {
        var fixedWidth = Scaled.Px((padding * 2f) + DotSize + DotGap);
        return new Vector2(fixedWidth + ImGui.CalcTextSize(text).X, Scaled.HeightFor(height));
    }

    private static void PaintWithDot(Vector2 min, Vector2 size, string text, Tone tone, PaletteColour fill, float padding)
    {
        var centreY = min.Y + (size.Y * 0.5f);
        var dotCentre = new Vector2(min.X + Scaled.Px(padding + (DotSize * 0.5f)), centreY);
        var textX = min.X + Scaled.Px(padding + DotSize + DotGap);
        var textPosition = new Vector2(textX, centreY - (ImGui.GetTextLineHeight() * 0.5f));

        Paint.Fill(min, min + size, Palette.Get(fill), FullRounding);
        Paint.Dot(dotCentre, DotSize, ToneColours.For(tone));
        Paint.Text(textPosition, Palette.Get(PaletteColour.TextSecondary), text);
    }
}
