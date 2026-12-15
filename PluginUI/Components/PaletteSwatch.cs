using System;
using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Utility.Raii;
using PluginUI.Drawing;
using PluginUI.Fonts;
using PluginUI.Theme;

namespace PluginUI.Components;

internal static class PaletteSwatch
{
    private const float MinimumHeight = 86f;
    private const float Padding = 10f;
    private const float Rounding = 8f;
    private const float SwatchSize = 33f;
    private const float NameGap = 9f;
    private const float LineGap = 3f;
    private const float ValueGap = 6f;
    private const float PickerWidth = 240f;
    private const string PickerId = "##picker";

    private const ImGuiColorEditFlags PickerFlags =
        ImGuiColorEditFlags.AlphaBar | ImGuiColorEditFlags.AlphaPreviewHalf | ImGuiColorEditFlags.NoSidePreview;

    internal static void Draw(PaletteEntry entry)
    {
        using var idScope = ImRaii.PushId((int)entry.Name);

        var colour = Palette.Get(entry.Name);
        var width = MathF.Max(ImGui.GetContentRegionAvail().X, 1f);
        var smallLine = MeasureLine(TextSize.Small);
        var microLine = MeasureLine(TextSize.Micro);
        var namesHeight = MathF.Max((smallLine * 2f) + Scaled.Px(LineGap), Scaled.Px(SwatchSize));
        var valuesHeight = Scaled.Px(ValueGap) + (microLine * 2f) + Scaled.Px(LineGap);
        var height = MathF.Max(Scaled.Px(MinimumHeight), namesHeight + valuesHeight + Scaled.Px(Padding * 2f));

        if (ImGui.InvisibleButton("##swatch", new Vector2(width, height)))
            ImGui.OpenPopup(PickerId);

        var min = ImGui.GetItemRectMin();
        var max = ImGui.GetItemRectMax();
        var fill = Interaction.Shade(Palette.Get(PaletteColour.SurfaceRaised));
        var contentMin = min + new Vector2(Scaled.Px(Padding));
        var valuesTop = contentMin.Y + namesHeight + Scaled.Px(ValueGap);
        Paint.Fill(min, max, fill, Rounding);

        using (ImRaii.PushClipRect(min, max, true))
        {
            PaintSample(contentMin, colour);
            PaintNames(contentMin, smallLine, entry.Label, colour);
            PaintValues(new Vector2(contentMin.X, valuesTop), microLine, colour);
        }

        UiTooltip.ForLastItem("Click to change this colour.");
        DrawPicker(entry, colour);
    }

    private static float MeasureLine(TextSize size)
    {
        using var font = UiFonts.Push(size);
        return ImGui.GetTextLineHeight();
    }

    private static void PaintSample(Vector2 min, Vector4 colour)
    {
        var max = min + new Vector2(Scaled.Px(SwatchSize));
        Paint.Fill(min, max, colour, Rounding);
        Paint.Outline(min, max, Palette.Get(PaletteColour.BorderDefault), Rounding);
    }

    private static void PaintNames(Vector2 min, float lineHeight, string label, Vector4 colour)
    {
        using var font = UiFonts.Push(TextSize.Small);
        var left = min.X + Scaled.Px(SwatchSize + NameGap);
        var hexTop = min.Y + lineHeight + Scaled.Px(LineGap);
        var red = HexColour.ToByte(colour.X);
        var green = HexColour.ToByte(colour.Y);
        var blue = HexColour.ToByte(colour.Z);
        Paint.Text(new Vector2(left, min.Y), Palette.Get(PaletteColour.TextPrimary), label);
        Paint.Text(new Vector2(left, hexTop), Palette.Get(PaletteColour.TextSecondary), $"#{red:X2}{green:X2}{blue:X2}");
    }

    private static void PaintValues(Vector2 min, float lineHeight, Vector4 colour)
    {
        using var font = UiFonts.Push(TextSize.Micro);
        var red = HexColour.ToByte(colour.X);
        var green = HexColour.ToByte(colour.Y);
        var blue = HexColour.ToByte(colour.Z);
        var alpha = HexColour.ToByte(colour.W);
        var secondLine = new Vector2(min.X, min.Y + lineHeight + Scaled.Px(LineGap));
        Paint.Text(min, Palette.Get(PaletteColour.TextSecondary), $"R:{red}  G:{green}  B:{blue}  A:{alpha}");
        Paint.Text(secondLine, Palette.Get(PaletteColour.TextMuted), $"({colour.X:F3}, {colour.Y:F3}, {colour.Z:F3}, {colour.W:F3})");
    }

    private static void DrawPicker(PaletteEntry entry, Vector4 colour)
    {
        using var background = ImRaii.PushColor(ImGuiCol.PopupBg, Palette.Get(PaletteColour.SurfaceCard));
        using var popup = ImRaii.Popup(PickerId);
        if (!popup.Success)
            return;

        UiText.Draw(entry.Label, Tone.Primary);
        ImGui.SetNextItemWidth(Scaled.Px(PickerWidth));
        if (ImGui.ColorPicker4("##colour", ref colour, PickerFlags))
            Palette.Set(entry.Name, colour);
    }
}
