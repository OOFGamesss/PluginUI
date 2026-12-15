using System;
using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Utility.Raii;
using PluginUI.Drawing;
using PluginUI.Theme;

namespace PluginUI.Layout;

internal ref struct ContentPanel : IDisposable
{
    private const float AccentWidth = 3f;
    private const float AccentInset = 22f;
    private const ImGuiWindowFlags ChildFlags =
        ImGuiWindowFlags.AlwaysUseWindowPadding | ImGuiWindowFlags.NoScrollbar | ImGuiWindowFlags.NoScrollWithMouse;

    private readonly ImGuiStoragePtr storage;
    private readonly uint heightKey;
    private readonly ColumnState outer;
    private readonly Vector2 padding;
    private readonly float addedHeight;
    private readonly ImRaii.StyleDisposable? spacing;
    private ImRaii.ChildDisposable child;

    internal ContentPanel(string id, PanelLook look, bool stretch)
    {
        padding = Scaled.Px(look.Padding);
        outer = ColumnState.Current;
        storage = ImGui.GetStateStorage();
        using (ImRaii.PushId(id))
            heightKey = ImGui.GetID("##height");

        var estimatedHeight = ImGui.GetFrameHeight() + (padding.Y * 2f);
        var contentHeight = storage.GetFloat(heightKey, estimatedHeight);
        var height = contentHeight;
        if (stretch)
            height = MathF.Max(contentHeight, HeightLeftInRow());

        addedHeight = height - contentHeight;

        var min = ImGui.GetCursorScreenPos();
        var size = new Vector2(MathF.Max(ImGui.GetContentRegionAvail().X, 1f), height);
        PaintPanel(min, min + size, look);

        using (ImRaii.PushStyle(ImGuiStyleVar.WindowPadding, padding))
            child = ImRaii.Child(id, size, false, ChildFlags);

        ColumnState.Current = default;
        spacing = ImRaii.PushStyle(ImGuiStyleVar.ItemSpacing, Scaled.Px(new Vector2(Tokens.ControlGap, look.Gap)));
    }

    internal readonly bool Success => child.Success;

    public void Dispose()
    {
        if (child.Success)
            RememberHeight();

        spacing?.Dispose();
        child.Dispose();
        ColumnState.Current = outer with { AddedHeight = outer.AddedHeight + addedHeight };
    }

    private readonly float HeightLeftInRow()
    {
        if (outer.RowHeight <= 0f)
            return 0f;

        var rowBottom = outer.Top + outer.RowHeight;
        return rowBottom - ImGui.GetCursorScreenPos().Y;
    }

    private readonly void RememberHeight()
    {
        var contentBottom = ImGuiP.GetCurrentWindow().DC.CursorMaxPos.Y;
        var contentHeight = contentBottom - ImGui.GetWindowPos().Y - ColumnState.Current.AddedHeight;
        storage.SetFloat(heightKey, MathF.Ceiling(contentHeight + padding.Y));
    }

    private static void PaintPanel(Vector2 min, Vector2 max, PanelLook look)
    {
        Paint.Fill(min, max, look.Fill, look.Rounding);

        if (look.HasOutline)
            Paint.Outline(min, max, Palette.Get(PaletteColour.BorderDefault), look.Rounding);

        if (!look.HasAccent)
            return;

        var accentMin = new Vector2(min.X, min.Y + Scaled.Px(AccentInset));
        var accentMax = new Vector2(min.X + Scaled.Px(AccentWidth), max.Y - Scaled.Px(AccentInset));
        Paint.Fill(accentMin, accentMax, Palette.Get(PaletteColour.AccentViolet), 1f);
    }
}
