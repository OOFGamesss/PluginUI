using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Utility.Raii;
using PluginUI.Drawing;
using PluginUI.Fonts;
using PluginUI.Theme;

namespace PluginUI.Components;

internal static class FieldStyle
{
    internal static void DrawLabel(string label, Tone tone = Tone.Muted)
    {
        if (label.Length == 0)
            return;

        using var spacing = ImRaii.PushStyle(ImGuiStyleVar.ItemSpacing, Scaled.Px(new Vector2(Tokens.ControlGap, Tokens.LabelGap)));
        UiText.DrawFitted(label, tone, TextSize.Small);
    }

    internal static void ReserveLabel()
    {
        using var font = UiFonts.Push(TextSize.Small);
        using var spacing = ImRaii.PushStyle(ImGuiStyleVar.ItemSpacing, Scaled.Px(new Vector2(Tokens.ControlGap, Tokens.LabelGap)));
        ImGui.Dummy(new Vector2(1f, ImGui.GetTextLineHeight()));
    }

    internal static Vector4 Fill()
    {
        var name = TableState.IsInRow ? PaletteColour.SurfaceInput : PaletteColour.SurfaceRaised;
        return Palette.Get(name);
    }

    internal static ImRaii.ColorDisposable PushColours(Vector4 fill) =>
        ImRaii.PushColor(ImGuiCol.FrameBg, fill)
            .Push(ImGuiCol.FrameBgHovered, Interaction.Hovered(fill))
            .Push(ImGuiCol.FrameBgActive, Interaction.Hovered(fill))
            .Push(ImGuiCol.Text, ValueColour())
            .Push(ImGuiCol.TextDisabled, Palette.Get(PaletteColour.TextMuted));

    internal static ImRaii.StyleDisposable PushSizes(float height)
    {
        var verticalPadding = (height - ImGui.GetTextLineHeight()) * 0.5f;
        var padding = new Vector2(Scaled.Px(Tokens.FieldPadding), verticalPadding);
        return ImRaii.PushStyle(ImGuiStyleVar.FramePadding, padding);
    }

    internal static Vector4 ValueColour()
    {
        var name = Interaction.IsDisabled ? PaletteColour.TextDisabled : PaletteColour.TextPrimary;
        return Palette.Get(name);
    }
}
