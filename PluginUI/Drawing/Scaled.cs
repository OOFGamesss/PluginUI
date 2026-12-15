using System;
using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Utility;

namespace PluginUI.Drawing;

internal static class Scaled
{
    private const float MinimumTextMargin = 4f;

    internal static float Px(float value) => value * ImGuiHelpers.GlobalScale;

    internal static Vector2 Px(Vector2 value) => value * ImGuiHelpers.GlobalScale;

    internal static float Unscaled(float pixels) => pixels / ImGuiHelpers.GlobalScale;

    internal static float HeightFor(float designHeight)
    {
        var textHeight = ImGui.GetTextLineHeight() + Px(MinimumTextMargin * 2f);
        return MathF.Max(Px(designHeight), textHeight);
    }
}
