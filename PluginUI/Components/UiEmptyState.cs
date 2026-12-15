using System;
using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface;
using PluginUI.Drawing;
using PluginUI.Fonts;
using PluginUI.Theme;

namespace PluginUI.Components;

public static class UiEmptyState
{
    private const float TileSize = 64f;
    private const float TileRounding = 16f;
    private const float TopSpace = 24f;
    private const float TextWidth = 240f;

    public static void Draw(FontAwesomeIcon icon, string title, string text)
    {
        var available = MathF.Max(ImGui.GetContentRegionAvail().X, 1f);
        ImGui.Dummy(new Vector2(available, Scaled.Px(TopSpace + TileSize)));

        var tileSize = new Vector2(Scaled.Px(TileSize));
        var tileLeft = ImGui.GetItemRectMin().X + ((available - tileSize.X) * 0.5f);
        var tileMin = new Vector2(tileLeft, ImGui.GetItemRectMax().Y - tileSize.Y);
        Paint.Fill(tileMin, tileMin + tileSize, Palette.Get(PaletteColour.ButtonSecondary), TileRounding);
        Paint.Icon(tileMin + (tileSize * 0.5f), IconSize.Hero, icon, Palette.Get(PaletteColour.TextMuted));

        using (UiFonts.Push(TextSize.Heading))
            CentredText.Draw(title, Palette.Get(PaletteColour.TextPrimary), available);

        using (UiFonts.Push(TextSize.Small))
            CentredText.Draw(text, Palette.Get(PaletteColour.TextMuted), Scaled.Px(TextWidth));
    }
}
