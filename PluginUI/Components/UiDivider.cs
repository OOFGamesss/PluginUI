using System;
using System.Numerics;
using Dalamud.Bindings.ImGui;
using PluginUI.Drawing;
using PluginUI.Layout;
using PluginUI.Theme;

namespace PluginUI.Components;

public static class UiDivider
{
    public static void Draw()
    {
        var width = MathF.Max(ImGui.GetContentRegionAvail().X, 1f);
        ImGui.Dummy(new Vector2(width, Scaled.Px(Tokens.BorderSize)));
        Paint.Fill(ImGui.GetItemRectMin(), ImGui.GetItemRectMax(), Palette.Get(PaletteColour.BorderDefault), 0f);
    }

    public static void DrawVertical()
    {
        var column = ColumnState.Current;
        if (!column.FitsContent)
        {
            Draw();
            return;
        }

        var height = MathF.Max(column.RowHeight, 1f);
        ImGui.Dummy(new Vector2(Scaled.Px(Tokens.BorderSize), height));
        Paint.Fill(ImGui.GetItemRectMin(), ImGui.GetItemRectMax(), Palette.Get(PaletteColour.BorderDefault), 0f);
        ColumnState.Current = column with { AddedHeight = column.AddedHeight + height };
    }
}
