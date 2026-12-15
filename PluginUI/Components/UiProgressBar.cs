using System;
using System.Numerics;
using Dalamud.Bindings.ImGui;
using PluginUI.Drawing;
using PluginUI.Theme;

namespace PluginUI.Components;

public static class UiProgressBar
{
    private const float MaximumWidth = 320f;
    private const float Height = 8f;
    private const float Rounding = 4f;

    public static void Draw(float fraction)
    {
        var available = MathF.Max(ImGui.GetContentRegionAvail().X, 1f);
        var width = MathF.Min(Scaled.Px(MaximumWidth), available);
        ImGui.Dummy(new Vector2(width, Scaled.Px(Height)));

        var min = ImGui.GetItemRectMin();
        var max = ImGui.GetItemRectMax();
        Paint.Fill(min, max, Palette.Get(PaletteColour.BorderDefault), Rounding);

        var filledWidth = width * Math.Clamp(fraction, 0f, 1f);
        if (filledWidth < 1f)
            return;

        var filledMax = new Vector2(min.X + filledWidth, max.Y);
        Paint.Fill(min, filledMax, Palette.Get(PaletteColour.AccentViolet), Rounding);
    }
}
