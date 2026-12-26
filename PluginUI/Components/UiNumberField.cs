using System;
using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface;
using Dalamud.Interface.Utility.Raii;
using PluginUI.Drawing;
using PluginUI.Fonts;
using PluginUI.Theme;

namespace PluginUI.Components;

public static class UiNumberField
{
    private const float StepButtonWidth = 26f;
    private const int Step = 1;
    private const int FastStep = 100;

    public static bool Draw(string id, string label, ref int value, int min, int max, string tooltip = "", int fastStep = FastStep)
    {
        using var idScope = ImRaii.PushId(id);
        var edited = value;

        using (ImRaii.Group())
        {
            FieldStyle.DrawLabel(label);
            DrawControl(ref edited, fastStep);
        }

        UiTooltip.ForLastItem(tooltip);

        var allowed = Math.Clamp(edited, min, max);
        if (edited == value || allowed == value)
            return false;

        value = allowed;
        return true;
    }

    public static bool Draw(string id, string label, ref float value, float min, float max, float step, int decimals, string tooltip = "")
    {
        using var idScope = ImRaii.PushId(id);
        var edited = value;

        using (ImRaii.Group())
        {
            FieldStyle.DrawLabel(label);
            DrawControl(ref edited, step, decimals);
        }

        UiTooltip.ForLastItem(tooltip);

        var allowed = Math.Clamp(edited, min, max);
        if (edited == value || allowed == value)
            return false;

        value = allowed;
        return true;
    }

    private static void DrawControl(ref int value, int fastStep)
    {
        var buttonSize = PaintFrame(out var inputWidth);
        var height = buttonSize.Y;

        using (FieldStyle.PushColours(Vector4.Zero))
        using (FieldStyle.PushSizes(height))
        {
            ImGui.SetNextItemWidth(inputWidth);
            ImGui.InputInt("##value", ref value, 0, 0);
        }

        var step = ImGui.GetIO().KeyCtrl ? fastStep : Step;
        var direction = DrawStepButtons(buttonSize);
        value += direction * step;
    }

    private static void DrawControl(ref float value, float step, int decimals)
    {
        var buttonSize = PaintFrame(out var inputWidth);
        var height = buttonSize.Y;
        var format = $"%.{Math.Max(decimals, 0)}f";

        using (FieldStyle.PushColours(Vector4.Zero))
        using (FieldStyle.PushSizes(height))
        {
            ImGui.SetNextItemWidth(inputWidth);
            ImGui.InputFloat("##value", ref value, 0f, 0f, format);
        }

        var direction = DrawStepButtons(buttonSize);
        value += direction * step;
    }

    private static Vector2 PaintFrame(out float inputWidth)
    {
        var width = MathF.Max(ImGui.GetContentRegionAvail().X, 1f);
        var height = Scaled.HeightFor(Tokens.ControlHeight);
        var start = ImGui.GetCursorScreenPos();
        var buttonSize = new Vector2(Scaled.Px(StepButtonWidth), height);
        inputWidth = MathF.Max(width - (buttonSize.X * 2f), 1f);
        Paint.Fill(start, start + new Vector2(width, height), FieldStyle.Fill(), Tokens.ControlRounding);
        return buttonSize;
    }

    private static int DrawStepButtons(Vector2 buttonSize)
    {
        var direction = 0;

        ImGui.SameLine(0f, 0f);
        if (DrawStepButton("##less", FontAwesomeIcon.Minus, buttonSize))
            direction -= 1;

        ImGui.SameLine(0f, 0f);
        if (DrawStepButton("##more", FontAwesomeIcon.Plus, buttonSize))
            direction += 1;

        return direction;
    }

    private static bool DrawStepButton(string id, FontAwesomeIcon icon, Vector2 size)
    {
        var pressed = RepeatButton.Place(id, size);
        var centre = (ImGui.GetItemRectMin() + ImGui.GetItemRectMax()) * 0.5f;
        Paint.Icon(centre, IconSize.Small, icon, StepButtonColour.ForLastItem());
        return pressed;
    }
}
