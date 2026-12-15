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
        using var font = UiFonts.Push(TextSize.Small);

        var padding = Scaled.Px(new Vector2(Tokens.ControlGap, VerticalPadding));
        var width = MathF.Max(ImGui.GetContentRegionAvail().X, 1f);
        var textWidth = MathF.Max(width - (padding.X * 2f), 1f);
        var textHeight = ImGui.CalcTextSize(text, false, textWidth).Y;
        var height = MathF.Max(Scaled.Px(Height), textHeight + (padding.Y * 2f));

        ImGui.Dummy(new Vector2(width, height));
        var min = ImGui.GetItemRectMin();
        var textMin = new Vector2(min.X + padding.X, min.Y + ((height - textHeight) * 0.5f));
        Paint.Fill(min, ImGui.GetItemRectMax(), Palette.Get(PaletteColour.SurfaceRaised), Rounding);
        Paint.WrappedText(textMin, ToneColours.For(tone), text, textWidth);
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
}
