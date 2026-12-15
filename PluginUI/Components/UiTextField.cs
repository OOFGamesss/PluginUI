using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Utility.Raii;
using PluginUI.Drawing;
using PluginUI.Fonts;
using PluginUI.Theme;

namespace PluginUI.Components;

public static class UiTextField
{
    private const float InlineLabelWidth = 180f;
    private const float InlineMinimumWidth = 480f;

    public static bool Draw(string id, string label, ref string value, int maxLength, string hint = "", string tooltip = "")
    {
        using var idScope = ImRaii.PushId(id);
        bool changed;

        using (ImRaii.Group())
        {
            FieldStyle.DrawLabel(label);
            changed = DrawInput(ref value, maxLength, hint);
        }

        UiTooltip.ForLastItem(tooltip);
        return changed;
    }

    public static bool DrawInline(string id, string label, ref string value, int maxLength, string tooltip = "")
    {
        var isNarrow = ImGui.GetContentRegionAvail().X < Scaled.Px(InlineMinimumWidth);
        if (isNarrow)
            return Draw(id, label, ref value, maxLength, "", tooltip);

        using var idScope = ImRaii.PushId(id);
        bool changed;

        using (ImRaii.Group())
        {
            var start = ImGui.GetCursorScreenPos();
            DrawInlineLabel(start, label);
            ImGui.SetCursorScreenPos(new Vector2(start.X + Scaled.Px(InlineLabelWidth + Tokens.ControlGap), start.Y));
            changed = DrawInput(ref value, maxLength, "");
        }

        UiTooltip.ForLastItem(tooltip);
        return changed;
    }

    private static bool DrawInput(ref string value, int maxLength, string hint)
    {
        var height = Scaled.HeightFor(Tokens.ControlHeight);
        using var colours = FieldStyle.PushColours(Palette.Get(PaletteColour.SurfaceRaised));
        using var sizes = FieldStyle.PushSizes(height);

        ImGui.SetNextItemWidth(ImGui.GetContentRegionAvail().X);
        return ImGui.InputTextWithHint("##value", hint, ref value, maxLength);
    }

    private static void DrawInlineLabel(Vector2 start, string label)
    {
        var height = Scaled.HeightFor(Tokens.ControlHeight);
        var name = Interaction.IsDisabled ? PaletteColour.TextDisabled : PaletteColour.AccentLavender;

        using var font = UiFonts.Push(TextSize.Small);
        var top = start.Y + ((height - ImGui.GetTextLineHeight()) * 0.5f);
        Paint.FittedText(new Vector2(start.X, top), Palette.Get(name), label, Scaled.Px(InlineLabelWidth));
    }
}
