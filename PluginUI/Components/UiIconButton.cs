using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface;
using Dalamud.Interface.Utility.Raii;
using PluginUI.Drawing;
using PluginUI.Fonts;
using PluginUI.Theme;

namespace PluginUI.Components;

public static class UiIconButton
{
    public static bool Draw(string id, FontAwesomeIcon icon, string tooltip, Variant variant = Variant.Secondary) =>
        DrawSquare(id, icon, tooltip, variant, Tokens.ControlHeight);

    public static bool DrawSmall(string id, FontAwesomeIcon icon, string tooltip, Variant variant = Variant.Secondary) =>
        DrawSquare(id, icon, tooltip, variant, Tokens.SmallControlHeight);

    public static void AlignTextToSmall()
    {
        var height = Scaled.HeightFor(Tokens.SmallControlHeight);
        var verticalPadding = (height - ImGui.GetTextLineHeight()) * 0.5f;
        var padding = new Vector2(ImGui.GetStyle().FramePadding.X, verticalPadding);

        using var style = ImRaii.PushStyle(ImGuiStyleVar.FramePadding, padding);
        ImGui.AlignTextToFramePadding();
    }

    private static bool DrawSquare(string id, FontAwesomeIcon icon, string tooltip, Variant variant, float designHeight)
    {
        using var idScope = ImRaii.PushId(id);

        var size = new Vector2(Scaled.HeightFor(designHeight));
        var clicked = ImGui.InvisibleButton("##button", size);
        var min = ImGui.GetItemRectMin();
        var max = ImGui.GetItemRectMax();
        var isDisabled = Interaction.IsDisabled;
        var colours = isDisabled ? VariantColours.Disabled() : VariantColours.For(variant);

        Paint.Fill(min, max, Interaction.Shade(colours.Fill), Tokens.ControlRounding);
        if (UiButton.HasOutline(variant) && !isDisabled)
            Paint.Outline(min, max, Palette.Get(PaletteColour.BorderDefault), Tokens.ControlRounding);

        Paint.Icon((min + max) * 0.5f, IconSize.Small, icon, colours.Label);
        UiTooltip.ForLastItem(tooltip);
        return clicked;
    }
}
