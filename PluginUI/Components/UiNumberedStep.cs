using System;
using System.Numerics;
using Dalamud.Bindings.ImGui;
using PluginUI.Drawing;
using PluginUI.Fonts;
using PluginUI.Theme;

namespace PluginUI.Components;

public static class UiNumberedStep
{
    private const float TileSize = 28f;
    private const float TileRounding = 8f;

    public static void Draw(int number, string text)
    {
        var tileSize = new Vector2(MathF.Max(Scaled.Px(TileSize), ImGui.GetTextLineHeight()));
        var textOffset = tileSize.X + Scaled.Px(Tokens.ControlGap);
        var textWidth = MathF.Max(ImGui.GetContentRegionAvail().X - textOffset, 1f);
        var textSize = ImGui.CalcTextSize(text, false, textWidth);
        var height = MathF.Max(tileSize.Y, textSize.Y);

        ImGui.Dummy(new Vector2(textOffset + textWidth, height));
        var min = ImGui.GetItemRectMin();
        var tileMin = new Vector2(min.X, min.Y + ((height - tileSize.Y) * 0.5f));
        var textMin = new Vector2(min.X + textOffset, min.Y + ((height - textSize.Y) * 0.5f));
        Paint.Fill(tileMin, tileMin + tileSize, Palette.Get(PaletteColour.SurfaceRaised), TileRounding);
        Paint.WrappedText(textMin, Palette.Get(PaletteColour.TextSecondary), text, textWidth);

        using var font = UiFonts.Push(TextSize.Small);
        var numberSize = ImGui.CalcTextSize($"{number:00}");
        var numberMin = tileMin + ((tileSize - numberSize) * 0.5f);
        Paint.Text(numberMin, Palette.Get(PaletteColour.AccentLavender), $"{number:00}");
    }
}
