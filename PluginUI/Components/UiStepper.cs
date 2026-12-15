using System;
using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface;
using Dalamud.Interface.Utility.Raii;
using PluginUI.Drawing;
using PluginUI.Fonts;
using PluginUI.Theme;

namespace PluginUI.Components;

public static class UiStepper
{
    private const float Width = 120f;
    private const float Height = 36f;
    private const float Rounding = 7f;
    private const float ButtonWidth = 43f;
    private const float DividerInset = 8f;

    public static bool Draw(string id, string label, ref int value, int min, int max, string tooltip = "")
    {
        using var idScope = ImRaii.PushId(id);
        var edited = value;

        using (ImRaii.Group())
        {
            var size = new Vector2(Scaled.Px(Width), Scaled.HeightFor(Height));
            var rowMin = ImGui.GetCursorScreenPos();
            var labelWidth = MathF.Max(ImGui.GetContentRegionAvail().X - size.X - Scaled.Px(Tokens.ControlGap), 0f);
            var labelTop = rowMin.Y + ((size.Y - ImGui.GetTextLineHeight()) * 0.5f);
            Paint.FittedText(new Vector2(rowMin.X, labelTop), LabelColour(), label, labelWidth);

            var controlMin = new Vector2(rowMin.X + labelWidth + Scaled.Px(Tokens.ControlGap), rowMin.Y);
            DrawControl(controlMin, size, ref edited);
        }

        UiTooltip.ForLastItem(tooltip);

        var allowed = Math.Clamp(edited, min, max);
        if (edited == value || allowed == value)
            return false;

        value = allowed;
        return true;
    }

    private static void DrawControl(Vector2 min, Vector2 size, ref int value)
    {
        var max = min + size;
        var buttonSize = new Vector2(Scaled.Px(ButtonWidth), size.Y);
        Paint.Fill(min, max, Palette.Get(PaletteColour.SurfaceInput), Rounding);
        Paint.Outline(min, max, Palette.Get(PaletteColour.BorderDefault), Rounding);
        PaintDivider(min.X + buttonSize.X, min.Y, max.Y);
        PaintDivider(max.X - buttonSize.X, min.Y, max.Y);
        PaintValue((min + max) * 0.5f, value);

        if (DrawButton("##less", min, buttonSize, FontAwesomeIcon.Minus))
            value--;

        if (DrawButton("##more", new Vector2(max.X - buttonSize.X, min.Y), buttonSize, FontAwesomeIcon.Plus))
            value++;
    }

    private static bool DrawButton(string id, Vector2 min, Vector2 size, FontAwesomeIcon icon)
    {
        ImGui.SetCursorScreenPos(min);
        var pressed = RepeatButton.Place(id, size);
        Paint.Icon(min + (size * 0.5f), IconSize.Small, icon, StepButtonColour.ForLastItem());
        return pressed;
    }

    private static void PaintDivider(float x, float top, float bottom)
    {
        var dividerMin = new Vector2(x, top + Scaled.Px(DividerInset));
        var dividerMax = new Vector2(x + Scaled.Px(Tokens.BorderSize), bottom - Scaled.Px(DividerInset));
        Paint.Fill(dividerMin, dividerMax, Palette.Get(PaletteColour.BorderDefault), 0f);
    }

    private static void PaintValue(Vector2 centre, int value)
    {
        var size = ImGui.CalcTextSize($"{value}");
        Paint.Text(centre - (size * 0.5f), FieldStyle.ValueColour(), $"{value}");
    }

    private static Vector4 LabelColour()
    {
        var name = Interaction.IsDisabled ? PaletteColour.TextDisabled : PaletteColour.TextSecondary;
        return Palette.Get(name);
    }
}
