using System.Numerics;
using Dalamud.Bindings.ImGui;

namespace PluginUI.Drawing;

internal static class RepeatButton
{
    private const ImGuiButtonFlags RepeatFlag = (ImGuiButtonFlags)ImGuiButtonFlagsPrivate.Repeat;

    internal static bool Place(string id, Vector2 size) => ImGui.InvisibleButton(id, size, RepeatFlag);
}
