using Dalamud.Bindings.ImGui;
using Dalamud.Interface;
using PluginUI.Theme;

namespace PluginUI.Components;

public static class UiGuardedButton
{
    public static bool Draw(
        string id,
        FontAwesomeIcon icon,
        string label,
        string tooltip,
        Variant variant = Variant.Accent,
        ButtonSize size = ButtonSize.Normal,
        bool fill = false)
    {
        var clicked = UiButton.Draw(id, icon, label, variant, size, fill);

        if (ImGui.IsItemHovered(ImGuiHoveredFlags.AllowWhenDisabled))
            UiTooltip.ForLastItem($"{tooltip}\n\nHold Ctrl and click. This cannot be undone.");

        return clicked && ImGui.GetIO().KeyCtrl;
    }
}
