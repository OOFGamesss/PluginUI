using System;
using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface;
using Dalamud.Interface.Utility.Raii;
using PluginUI.Drawing;
using PluginUI.Fonts;
using PluginUI.Theme;

namespace PluginUI.Components;

public static class UiSearchCombo
{
    private const int MaximumFilterLength = 128;

    public static Scope Begin(
        string id,
        string label,
        string value,
        ref string filter,
        string hint = "Search...",
        ComboStyle style = ComboStyle.Filled,
        string tooltip = "")
    {
        var combo = UiCombo.Begin(id, label, value, style, tooltip);
        if (combo.Success)
            DrawFilter(ref filter, hint);

        return new Scope(combo);
    }

    public readonly ref struct Scope : IDisposable
    {
        private readonly UiCombo.Scope combo;

        internal Scope(UiCombo.Scope combo)
        {
            this.combo = combo;
        }

        public bool Success => combo.Success;

        public bool Option(string text, bool selected = false, bool enabled = true, string detail = "")
        {
            using var disabled = ImRaii.Disabled(!enabled);
            var clicked = combo.Option(text, selected, detail);
            return clicked && enabled;
        }

        public bool OptionWithAction(string text, bool selected, FontAwesomeIcon icon, Tone iconTone, string iconTooltip, out bool iconClicked) =>
            combo.OptionWithAction(text, selected, icon, iconTone, iconTooltip, out iconClicked);

        public void Empty(string text)
        {
            using var font = UiFonts.Push(TextSize.Small);
            var height = Scaled.HeightFor(Tokens.ControlHeight);
            var width = ImGui.CalcTextSize(text).X + Scaled.Px(Tokens.FieldPadding * 2f);
            ImGui.Dummy(new Vector2(width, height));

            var min = ImGui.GetItemRectMin();
            var textTop = min.Y + ((height - ImGui.GetTextLineHeight()) * 0.5f);
            Paint.Text(new Vector2(min.X + Scaled.Px(Tokens.FieldPadding), textTop), Palette.Get(PaletteColour.TextMuted), text);
        }

        public void Dispose() => combo.Dispose();
    }

    private static void DrawFilter(ref string filter, string hint)
    {
        var height = Scaled.HeightFor(Tokens.ControlHeight);
        using var colours = FieldStyle.PushColours(Palette.Get(PaletteColour.SurfaceRaised));
        using var sizes = FieldStyle.PushSizes(height);

        if (ImGui.IsWindowAppearing())
            ImGui.SetKeyboardFocusHere();

        ImGui.SetNextItemWidth(ImGui.GetContentRegionAvail().X);
        ImGui.InputTextWithHint("##filter", hint, ref filter, MaximumFilterLength);
    }
}
