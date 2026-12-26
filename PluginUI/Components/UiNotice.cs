using System;
using System.Numerics;
using Dalamud.Bindings.ImGui;
using PluginUI.Drawing;
using PluginUI.Fonts;
using PluginUI.Theme;

namespace PluginUI.Components;

public static class UiNotice
{
    private const float Height = 34f;
    private const float Rounding = 7f;
    private const float VerticalPadding = 9f;
    private const float CaptionGap = 14f;

    public static void Draw(string text, Tone tone = Tone.Secondary)
    {
        var width = MathF.Max(ImGui.GetContentRegionAvail().X, 1f);
        var size = Measure(text, width);
        ImGui.Dummy(size);
        PaintAt(ImGui.GetItemRectMin(), size, text, tone);
    }

    public static void DrawValue(string caption, string value)
    {
        var width = MathF.Max(ImGui.GetContentRegionAvail().X, 1f);
        ImGui.Dummy(new Vector2(width, Scaled.HeightFor(Height)));

        var min = ImGui.GetItemRectMin();
        var max = ImGui.GetItemRectMax();
        var centreY = (min.Y + max.Y) * 0.5f;
        var left = min.X + Scaled.Px(Tokens.ControlGap);
        var right = max.X - Scaled.Px(Tokens.ControlGap);
        Paint.Fill(min, max, Palette.Get(PaletteColour.SurfaceRaised), Tokens.ControlRounding);

        using (UiFonts.Push(TextSize.Micro))
        {
            var captionTop = centreY - (ImGui.GetTextLineHeight() * 0.5f);
            Paint.FittedText(new Vector2(left, captionTop), Palette.Get(PaletteColour.TextMuted), caption, right - left);
            left += ImGui.CalcTextSize(caption).X + Scaled.Px(CaptionGap);
        }

        var valueTop = centreY - (ImGui.GetTextLineHeight() * 0.5f);
        Paint.FittedText(new Vector2(left, valueTop), Palette.Get(PaletteColour.TextPrimary), value, right - left);
    }

    internal static Vector2 Measure(string text, float width)
    {
        using var font = UiFonts.Push(TextSize.Small);

        var textHeight = ImGui.CalcTextSize(text, false, TextWidth(width)).Y;
        var height = MathF.Max(Scaled.Px(Height), textHeight + Scaled.Px(VerticalPadding * 2f));
        return new Vector2(width, height);
    }

    internal static void PaintAt(Vector2 min, Vector2 size, string text, Tone tone)
    {
        using var font = UiFonts.Push(TextSize.Small);

        var textWidth = TextWidth(size.X);
        var textHeight = ImGui.CalcTextSize(text, false, textWidth).Y;
        var textMin = new Vector2(min.X + Scaled.Px(Tokens.ControlGap), min.Y + ((size.Y - textHeight) * 0.5f));
        Paint.Fill(min, min + size, Palette.Get(PaletteColour.SurfaceRaised), Rounding);
        Paint.WrappedText(textMin, ToneColours.For(tone), text, textWidth);
    }

    private static float TextWidth(float width) => MathF.Max(width - Scaled.Px(Tokens.ControlGap * 2f), 1f);
}
