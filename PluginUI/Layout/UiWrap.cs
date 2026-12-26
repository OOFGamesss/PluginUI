using Dalamud.Bindings.ImGui;
using Dalamud.Interface;
using PluginUI.Components;
using PluginUI.Drawing;
using PluginUI.Theme;

namespace PluginUI.Layout;

public static class UiWrap
{
    private const float RoundingAllowance = 1f;

    public static void BeforeButton(FontAwesomeIcon icon, string label, ButtonSize size = ButtonSize.Normal)
    {
        var width = UiButton.MeasureScaledWidth(icon, label, size);
        ContinueLine(width);
    }

    public static void BeforeIconButton() => ContinueLine(Scaled.HeightFor(Tokens.ControlHeight));

    private static void ContinueLine(float width)
    {
        var right = ImGui.GetCursorScreenPos().X + ImGui.GetContentRegionAvail().X;
        var left = ImGui.GetItemRectMax().X + ImGui.GetStyle().ItemSpacing.X;
        if (left + width <= right + RoundingAllowance)
            ImGui.SameLine();
    }
}
