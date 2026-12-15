using System;
using System.Numerics;
using Dalamud.Bindings.ImGui;

namespace PluginUI.Layout;

internal static class WindowArea
{
    internal static Vector2 Min
    {
        get
        {
            var window = ImGuiP.GetCurrentWindow();
            var min = window.InnerRect.Min;
            return new Vector2(min.X + window.WindowBorderSize, min.Y);
        }
    }

    internal static Vector2 Max
    {
        get
        {
            var window = ImGuiP.GetCurrentWindow();
            return window.InnerRect.Max - new Vector2(window.WindowBorderSize);
        }
    }

    internal static float Rounding
    {
        get
        {
            var window = ImGuiP.GetCurrentWindow();
            return MathF.Max(window.WindowRounding - window.WindowBorderSize, 0f);
        }
    }
}
