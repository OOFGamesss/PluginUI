using System;
using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Utility.Raii;
using PluginUI.Drawing;
using PluginUI.Fonts;
using PluginUI.Theme;

namespace PluginUI.Components;

public static class UiKeyRow
{
    private const float ChipWidth = 108f;
    private const float ChipHeight = 27f;
    private const float ChipPadding = 9f;

    private const float ButtonHeight = 24f;
    private const float ButtonRounding = 3f;
    private const float ButtonPadding = 9f;
    private const float ButtonKeyWidth = 270f;
    private const float ButtonKeyShare = 0.45f;

    public static void Draw(string key, string description)
    {
        using var font = UiFonts.Push(TextSize.Small);

        var available = MathF.Max(ImGui.GetContentRegionAvail().X, 1f);
        var keyWidth = ImGui.CalcTextSize(key).X + Scaled.Px(ChipPadding * 2f);
        var chipSize = new Vector2(MathF.Max(Scaled.Px(ChipWidth), keyWidth), Scaled.HeightFor(ChipHeight));
        var textOffset = chipSize.X + Scaled.Px(Tokens.ControlGap);
        var textWidth = MathF.Max(available - textOffset, 1f);
        var textHeight = ImGui.CalcTextSize(description, false, textWidth).Y;
        var height = MathF.Max(chipSize.Y, textHeight);

        ImGui.Dummy(new Vector2(available, height));
        var min = ImGui.GetItemRectMin();
        var chipMin = new Vector2(min.X, min.Y + ((height - chipSize.Y) * 0.5f));
        var keyTop = chipMin.Y + ((chipSize.Y - ImGui.GetTextLineHeight()) * 0.5f);
        var textTop = min.Y + ((height - textHeight) * 0.5f);

        Paint.Fill(chipMin, chipMin + chipSize, Palette.Get(PaletteColour.SurfaceRaised), Tokens.PopupRounding);
        Paint.Text(new Vector2(chipMin.X + Scaled.Px(ChipPadding), keyTop), Palette.Get(PaletteColour.AccentLavender), key);
        Paint.WrappedText(new Vector2(min.X + textOffset, textTop), Palette.Get(PaletteColour.TextSecondary), description, textWidth);
    }

    public static bool DrawButton(string id, string key, string description, string tooltip = "")
    {
        using var idScope = ImRaii.PushId(id);
        bool clicked;
        bool isShortened;

        using (UiFonts.Push(TextSize.Small))
        {
            var width = MathF.Max(ImGui.GetContentRegionAvail().X, 1f);
            clicked = ImGui.InvisibleButton("##key", new Vector2(width, Scaled.HeightFor(ButtonHeight)));

            var min = ImGui.GetItemRectMin();
            var max = ImGui.GetItemRectMax();
            var textTop = (min.Y + max.Y - ImGui.GetTextLineHeight()) * 0.5f;
            var keyLeft = min.X + Scaled.Px(ButtonPadding);
            var keyWidth = MathF.Min(Scaled.Px(ButtonKeyWidth), width * ButtonKeyShare);
            var textLeft = keyLeft + keyWidth + Scaled.Px(Tokens.ControlGap);
            var textWidth = max.X - Scaled.Px(ButtonPadding) - textLeft;
            var fill = Interaction.Shade(Palette.Get(PaletteColour.SurfaceRaised));

            Paint.Fill(min, max, fill, ButtonRounding);
            Paint.FittedText(new Vector2(keyLeft, textTop), Palette.Get(PaletteColour.TextPrimary), key, keyWidth);
            Paint.FittedText(new Vector2(textLeft, textTop), Palette.Get(PaletteColour.TextSecondary), description, textWidth);

            var keyFits = Paint.Fits(key, keyWidth);
            var descriptionFits = Paint.Fits(description, textWidth);
            isShortened = !keyFits || !descriptionFits;
        }

        var hoverText = isShortened ? FullText(key, description, tooltip) : tooltip;
        UiTooltip.ForLastItem(hoverText);
        return clicked;
    }

    private static string FullText(string key, string description, string tooltip)
    {
        var text = $"{key}\n{description}";
        if (tooltip.Length == 0)
            return text;

        return $"{text}\n\n{tooltip}";
    }
}
