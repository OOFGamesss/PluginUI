using System;
using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface;
using Dalamud.Interface.Utility.Raii;
using PluginUI.Drawing;
using PluginUI.Fonts;
using PluginUI.Theme;

namespace PluginUI.Components;

public static class UiCheckbox
{
    private const float LabelGap = 10f;

    public static bool Draw(string id, string label, ref bool value, string tooltip = "")
    {
        using var idScope = ImRaii.PushId(id);

        var boxSize = Scaled.Px(Tokens.CheckboxSize);
        var labelOffset = boxSize + Scaled.Px(LabelGap);
        var labelWidth = MathF.Max(ImGui.GetContentRegionAvail().X - labelOffset, 1f);
        var labelSize = ImGui.CalcTextSize(label, false, labelWidth);
        var size = new Vector2(labelOffset + labelSize.X, MathF.Max(boxSize, labelSize.Y));

        var clicked = ImGui.InvisibleButton("##checkbox", size);
        if (clicked)
            value = !value;

        var min = ImGui.GetItemRectMin();
        var lineHeight = ImGui.GetTextLineHeight();
        var boxTop = min.Y + MathF.Max((lineHeight - boxSize) * 0.5f, 0f);
        var labelTop = min.Y + MathF.Max((boxSize - lineHeight) * 0.5f, 0f);
        PaintBox(new Vector2(min.X, boxTop), boxSize, value);
        Paint.WrappedText(new Vector2(min.X + labelOffset, labelTop), LabelColour(), label, labelWidth);

        UiTooltip.ForLastItem(tooltip);
        return clicked;
    }

    internal static void PaintBox(Vector2 min, float size, bool value)
    {
        var max = min + new Vector2(size);
        var isDisabled = Interaction.IsDisabled;
        var fill = Palette.Get(PaletteColour.BorderSubtle);
        if (value && !isDisabled)
            fill = Palette.Get(PaletteColour.AccentViolet);

        Paint.Fill(min, max, Interaction.Shade(fill), Tokens.ControlRounding);
        if (!value)
            return;

        var tick = isDisabled ? PaletteColour.TextDisabled : PaletteColour.TextPrimary;
        Paint.Icon((min + max) * 0.5f, IconSize.Small, FontAwesomeIcon.Check, Palette.Get(tick));
    }

    private static Vector4 LabelColour()
    {
        var name = Interaction.IsDisabled ? PaletteColour.TextDisabled : PaletteColour.TextSecondary;
        return Palette.Get(name);
    }
}
