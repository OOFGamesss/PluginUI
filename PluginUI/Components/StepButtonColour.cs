using System.Numerics;
using Dalamud.Bindings.ImGui;
using PluginUI.Drawing;
using PluginUI.Theme;

namespace PluginUI.Components;

internal static class StepButtonColour
{
    internal static Vector4 ForLastItem()
    {
        if (Interaction.IsDisabled)
            return Palette.Get(PaletteColour.TextDisabled);

        var name = ImGui.IsItemHovered() ? PaletteColour.TextPrimary : PaletteColour.TextMuted;
        return Palette.Get(name);
    }
}
