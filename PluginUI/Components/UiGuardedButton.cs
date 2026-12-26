using Dalamud.Bindings.ImGui;
using Dalamud.Interface;
using PluginUI.Theme;

namespace PluginUI.Components;

public static class UiGuardedButton
{
    private const string GuardSentence = "Hold Ctrl and click. This cannot be undone.";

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
        ShowTooltip(tooltip);
        return clicked && ImGui.GetIO().KeyCtrl;
    }

    public static bool DrawIcon(string id, FontAwesomeIcon icon, string tooltip, Variant variant = Variant.Accent)
    {
        var clicked = UiIconButton.Draw(id, icon, "", variant);
        ShowTooltip(tooltip);
        return clicked && ImGui.GetIO().KeyCtrl;
    }

    private static void ShowTooltip(string tooltip)
    {
        if (!ImGui.IsItemHovered(ImGuiHoveredFlags.AllowWhenDisabled))
            return;

        var text = tooltip.Length > 0 ? $"{tooltip}\n\n{GuardSentence}" : GuardSentence;
        UiTooltip.ForLastItem(text);
    }
}
