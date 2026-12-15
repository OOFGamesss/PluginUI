using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Utility.Raii;
using PluginUI.Drawing;
using PluginUI.Theme;

namespace PluginUI.Components;

public static class UiTooltip
{
    public static void ForLastItem(string text)
    {
        if (string.IsNullOrEmpty(text))
            return;

        if (!ImGui.IsItemHovered(ImGuiHoveredFlags.AllowWhenDisabled))
            return;

        using var tooltip = ImRaii.Tooltip();
        using var colour = ImRaii.PushColor(ImGuiCol.Text, Palette.Get(PaletteColour.TextSecondary));
        using var wrap = ImRaii.TextWrapPos(Scaled.Px(Tokens.TooltipWidth));
        ImGui.TextUnformatted(text);
    }
}
