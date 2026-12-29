using System;
using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Utility;
using PluginUI.Layout;
using PluginUI.Theme;

namespace PluginUI.Drawing;

internal static class Scaled
{
    private const float MinimumTextMargin = 4f;

    internal static WindowScale Window { get; set; } = WindowScale.Normal;

    private static float Factor => ImGuiHelpers.GlobalScale * WindowFactor;

    private static float WindowFactor => Window == WindowScale.Compact ? Tokens.CompactScale : 1f;

    internal static float Px(float value) => value * Factor;

    internal static Vector2 Px(Vector2 value) => value * Factor;

    internal static float Unscaled(float pixels) => pixels / Factor;

    internal static float HeightFor(float designHeight)
    {
        var textHeight = ImGui.GetTextLineHeight() + Px(MinimumTextMargin * 2f);
        return MathF.Max(Px(designHeight), textHeight);
    }
}
