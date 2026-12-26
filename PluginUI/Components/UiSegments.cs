using System;
using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Utility.Raii;
using PluginUI.Drawing;
using PluginUI.Theme;

namespace PluginUI.Components;

public static class UiSegments
{
    private const float SidePadding = 12f;

    public static Scope Begin(string id, string label) => new(id, label);

    public ref struct Scope : IDisposable
    {
        private readonly ImRaii.IdDisposable idScope;
        private readonly float right;
        private bool hasOption;

        internal Scope(string id, string label)
        {
            idScope = ImRaii.PushId(id);
            FieldStyle.DrawLabel(label);
            right = ImGui.GetCursorScreenPos().X + ImGui.GetContentRegionAvail().X;
        }

        public bool Option(string text, bool selected, bool muted = false, string tooltip = "")
        {
            var gap = Scaled.Px(Tokens.RowGap);
            var naturalWidth = ImGui.CalcTextSize(text).X + Scaled.Px(SidePadding * 2f);
            if (hasOption)
                ContinueLine(naturalWidth, gap);

            hasOption = true;
            return DrawOption(text, naturalWidth, selected, muted, tooltip);
        }

        public void Dispose() => idScope.Dispose();

        private readonly void ContinueLine(float width, float gap)
        {
            var nextRight = ImGui.GetItemRectMax().X + gap + width;
            if (nextRight <= right)
            {
                ImGui.SameLine(0f, gap);
                return;
            }

            var spacing = ImGui.GetStyle().ItemSpacing.Y;
            ImGui.SetCursorPosY(ImGui.GetCursorPosY() - spacing + gap);
        }
    }

    private static bool DrawOption(string text, float naturalWidth, bool selected, bool muted, string tooltip)
    {
        using var idScope = ImRaii.PushId(text);

        var available = MathF.Max(ImGui.GetContentRegionAvail().X, 1f);
        var width = MathF.Min(naturalWidth, available);
        var clicked = ImGui.InvisibleButton("##segment", new Vector2(width, Scaled.HeightFor(Tokens.ControlHeight)));
        var min = ImGui.GetItemRectMin();
        var max = ImGui.GetItemRectMax();
        var padding = Scaled.Px(SidePadding);
        var textTop = (min.Y + max.Y - ImGui.GetTextLineHeight()) * 0.5f;
        var isHighlighted = selected && !Interaction.IsDisabled;
        var fill = isHighlighted ? Palette.Get(PaletteColour.AccentViolet) : FieldStyle.Fill();

        Paint.Fill(min, max, Interaction.Shade(fill), Tokens.ControlRounding);
        Paint.FittedText(new Vector2(min.X + padding, textTop), TextColour(selected, muted), text, width - (padding * 2f));
        UiTooltip.ForLastItem(tooltip);
        return clicked && !selected;
    }

    private static Vector4 TextColour(bool selected, bool muted)
    {
        if (Interaction.IsDisabled)
            return Palette.Get(PaletteColour.TextDisabled);

        if (selected)
            return Palette.Get(PaletteColour.TextPrimary);

        return Palette.Get(muted ? PaletteColour.TextDisabled : PaletteColour.TextSecondary);
    }
}
