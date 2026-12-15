using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Utility.Raii;
using PluginUI.Drawing;
using PluginUI.Theme;

namespace PluginUI.Layout;

internal static class WindowStyle
{
    private static readonly Vector2 ItemSpacing = new(Tokens.ControlGap, Tokens.ControlGap);
    private static readonly Vector2 ItemInnerSpacing = new(8f, 6f);
    private static readonly Vector2 FramePadding = new(Tokens.FieldPadding, 6f);

    internal static ImRaii.ColorDisposable PushFrameColours()
    {
        var violet = Palette.Get(PaletteColour.AccentViolet);

        return ImRaii.PushColor(ImGuiCol.WindowBg, Palette.Get(PaletteColour.SurfaceCanvas))
            .Push(ImGuiCol.ResizeGrip, Palette.Get(PaletteColour.BorderDefault))
            .Push(ImGuiCol.ResizeGripHovered, violet)
            .Push(ImGuiCol.ResizeGripActive, Interaction.Pressed(violet));
    }

    internal static ImRaii.ColorDisposable PushColours()
    {
        var raised = Palette.Get(PaletteColour.SurfaceRaised);
        var secondary = Palette.Get(PaletteColour.ButtonSecondary);
        var violet = Palette.Get(PaletteColour.AccentViolet);
        var border = Palette.Get(PaletteColour.BorderDefault);
        var thumb = Palette.Get(PaletteColour.TextDisabled);

        var colours = ImRaii.PushColor(ImGuiCol.ChildBg, Vector4.Zero)
            .Push(ImGuiCol.PopupBg, raised)
            .Push(ImGuiCol.Border, border)
            .Push(ImGuiCol.BorderShadow, Vector4.Zero)
            .Push(ImGuiCol.Separator, border);

        colours.Push(ImGuiCol.Text, Palette.Get(PaletteColour.TextSecondary))
            .Push(ImGuiCol.TextDisabled, Palette.Get(PaletteColour.TextMuted))
            .Push(ImGuiCol.TextSelectedBg, Interaction.WithOpacity(violet, Tokens.DimOpacity))
            .Push(ImGuiCol.CheckMark, violet)
            .Push(ImGuiCol.SliderGrab, violet)
            .Push(ImGuiCol.SliderGrabActive, Interaction.Hovered(violet))
            .Push(ImGuiCol.NavHighlight, Palette.Get(PaletteColour.AccentLavender));

        colours.Push(ImGuiCol.FrameBg, raised)
            .Push(ImGuiCol.FrameBgHovered, Interaction.Hovered(raised))
            .Push(ImGuiCol.FrameBgActive, Interaction.Pressed(raised))
            .Push(ImGuiCol.Button, secondary)
            .Push(ImGuiCol.ButtonHovered, Interaction.Hovered(secondary))
            .Push(ImGuiCol.ButtonActive, Interaction.Pressed(secondary))
            .Push(ImGuiCol.Header, raised)
            .Push(ImGuiCol.HeaderHovered, Interaction.Hovered(raised))
            .Push(ImGuiCol.HeaderActive, Interaction.Pressed(raised));

        colours.Push(ImGuiCol.ScrollbarBg, Palette.Get(PaletteColour.BorderSubtle))
            .Push(ImGuiCol.ScrollbarGrab, thumb)
            .Push(ImGuiCol.ScrollbarGrabHovered, Interaction.Hovered(thumb))
            .Push(ImGuiCol.ScrollbarGrabActive, Interaction.Pressed(thumb));

        return colours;
    }

    internal static ImRaii.StyleDisposable PushSizes()
    {
        var border = Scaled.Px(Tokens.BorderSize);

        var sizes = ImRaii.PushStyle(ImGuiStyleVar.WindowPadding, Scaled.Px(Tokens.PopupPadding))
            .Push(ImGuiStyleVar.WindowRounding, Scaled.Px(Tokens.PopupRounding))
            .Push(ImGuiStyleVar.ChildRounding, 0f)
            .Push(ImGuiStyleVar.ChildBorderSize, 0f)
            .Push(ImGuiStyleVar.PopupRounding, Scaled.Px(Tokens.PopupRounding))
            .Push(ImGuiStyleVar.PopupBorderSize, border);

        sizes.Push(ImGuiStyleVar.FramePadding, Scaled.Px(FramePadding))
            .Push(ImGuiStyleVar.FrameRounding, Scaled.Px(Tokens.ControlRounding))
            .Push(ImGuiStyleVar.FrameBorderSize, 0f)
            .Push(ImGuiStyleVar.ItemSpacing, Scaled.Px(ItemSpacing))
            .Push(ImGuiStyleVar.ItemInnerSpacing, Scaled.Px(ItemInnerSpacing))
            .Push(ImGuiStyleVar.CellPadding, Vector2.Zero)
            .Push(ImGuiStyleVar.ScrollbarSize, Scaled.Px(Tokens.ScrollbarSize))
            .Push(ImGuiStyleVar.ScrollbarRounding, Scaled.Px(Tokens.ScrollbarRounding))
            .Push(ImGuiStyleVar.DisabledAlpha, 1f);

        return sizes;
    }

    internal static ImRaii.ColorDisposable HideScrollbar(bool hidden) =>
        ImRaii.PushColor(ImGuiCol.ScrollbarBg, Vector4.Zero, hidden)
            .Push(ImGuiCol.ScrollbarGrab, Vector4.Zero, hidden)
            .Push(ImGuiCol.ScrollbarGrabHovered, Vector4.Zero, hidden)
            .Push(ImGuiCol.ScrollbarGrabActive, Vector4.Zero, hidden);
}
