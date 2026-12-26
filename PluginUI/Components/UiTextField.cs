using System;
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
    private const int MultilineMinimumLines = 3;
    private const float MultilineMaximumHeight = 250f;

    public static bool Draw(string id, string label, ref string value, int maxLength, string hint = "", string tooltip = "")
    {
        using var idScope = ImRaii.PushId(id);
        bool changed;

        using (ImRaii.Group())
        {
            FieldStyle.DrawLabel(label);
            changed = DrawInput(ref value, maxLength, hint, ImGuiInputTextFlags.None);
        }

        UiTooltip.ForLastItem(tooltip);
        return changed;
    }

    public static bool DrawPassword(string id, string label, ref string value, int maxLength, string hint = "", string tooltip = "")
    {
        using var idScope = ImRaii.PushId(id);
        bool changed;

        using (ImRaii.Group())
        {
            FieldStyle.DrawLabel(label);
            changed = DrawInput(ref value, maxLength, hint, ImGuiInputTextFlags.Password);
        }

        UiTooltip.ForLastItem(tooltip);
        return changed;
    }

    public static bool DrawDigits(string id, string label, ref string value, int maxLength, string hint = "", string tooltip = "")
    {
        using var idScope = ImRaii.PushId(id);
        bool submitted;

        using (ImRaii.Group())
        {
            FieldStyle.DrawLabel(label);
            submitted = DrawInput(ref value, maxLength, hint, ImGuiInputTextFlags.CharsDecimal | ImGuiInputTextFlags.EnterReturnsTrue);
        }

        UiTooltip.ForLastItem(tooltip);
        return submitted;
    }

    public static bool DrawMultiline(string id, string label, ref string value, int maxLength, string tooltip = "")
    {
        using var idScope = ImRaii.PushId(id);
        bool changed;

        using (ImRaii.Group())
        {
            FieldStyle.DrawLabel(label);
            changed = DrawMultilineInput(ref value, maxLength);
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
            changed = DrawInput(ref value, maxLength, "", ImGuiInputTextFlags.None);
        }

        UiTooltip.ForLastItem(tooltip);
        return changed;
    }

    private static bool DrawInput(ref string value, int maxLength, string hint, ImGuiInputTextFlags flags)
    {
        var height = Scaled.HeightFor(Tokens.ControlHeight);
        using var colours = FieldStyle.PushColours(FieldStyle.Fill());
        using var sizes = FieldStyle.PushSizes(height);

        ImGui.SetNextItemWidth(ImGui.GetContentRegionAvail().X);
        return ImGui.InputTextWithHint("##value", hint, ref value, maxLength, flags);
    }

    private static bool DrawMultilineInput(ref string value, int maxLength)
    {
        var controlHeight = Scaled.HeightFor(Tokens.ControlHeight);
        var verticalPadding = (controlHeight - ImGui.GetTextLineHeight()) * 0.5f;
        var lineCount = Math.Max(MultilineMinimumLines, CountLines(value) + 1);
        var contentHeight = (ImGui.GetTextLineHeight() * lineCount) + (verticalPadding * 2f);
        var height = MathF.Min(contentHeight, Scaled.Px(MultilineMaximumHeight));
        var width = MathF.Max(ImGui.GetContentRegionAvail().X, 1f);

        using var colours = FieldStyle.PushColours(FieldStyle.Fill());
        using var sizes = FieldStyle.PushSizes(controlHeight);
        return ImGui.InputTextMultiline("##value", ref value, maxLength, new Vector2(width, height));
    }

    private static int CountLines(string value)
    {
        var lines = 1;
        foreach (var character in value)
        {
            if (character == '\n')
                lines++;
        }

        return lines;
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
