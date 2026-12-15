using System;
using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface;
using Dalamud.Interface.Utility.Raii;
using PluginUI.Drawing;
using PluginUI.Fonts;
using PluginUI.Theme;

namespace PluginUI.Components;

public static class UiCombo
{
    private const float RowHeight = 37f;
    private const float OutlinedPadding = 15f;
    private const float CaretBox = 16f;
    private const float ValueGap = 8f;
    private const float OptionHeight = 34f;
    private const float OptionPadding = 13f;
    private const float OptionRounding = 3f;
    private const ImGuiComboFlags ComboFlags = ImGuiComboFlags.NoArrowButton | ImGuiComboFlags.HeightLarge;

    private static readonly Vector2 ListPadding = new(1f, 4f);

    public static Scope Begin(string id, string label, string value, ComboStyle style = ComboStyle.Filled, string tooltip = "") =>
        new(id, label, value, style, tooltip);

    public ref struct Scope : IDisposable
    {
        private readonly ImRaii.IdDisposable idScope;
        private ImRaii.ComboDisposable combo;

        internal Scope(string id, string label, string value, ComboStyle style, string tooltip)
        {
            idScope = ImRaii.PushId(id);

            if (style != ComboStyle.Row)
                FieldStyle.DrawLabel(label, style == ComboStyle.Outlined ? Tone.Secondary : Tone.Muted);

            var min = ImGui.GetCursorScreenPos();
            var width = MathF.Max(ImGui.GetContentRegionAvail().X, 1f);
            var size = new Vector2(width, HeightFor(style));
            var drawList = ImGui.GetWindowDrawList();

            combo = BeginList(size, style);

            if (style == ComboStyle.Row)
                PaintRow(drawList, min, size, label, value);
            else
                PaintField(drawList, min, size, value, style);

            if (!combo.Success)
                UiTooltip.ForLastItem(tooltip);
        }

        public readonly bool Success => combo.Success;

        public readonly bool Option(string text, bool selected)
        {
            using var optionId = ImRaii.PushId(text);
            using var spacing = ImRaii.PushStyle(ImGuiStyleVar.ItemSpacing, Vector2.Zero);

            var padding = Scaled.Px(OptionPadding);
            var naturalWidth = ImGui.CalcTextSize(text).X + (padding * 2f);
            var width = MathF.Max(naturalWidth, ImGui.GetContentRegionAvail().X);
            var clicked = ImGui.InvisibleButton("##option", new Vector2(width, Scaled.HeightFor(OptionHeight)));

            var min = ImGui.GetItemRectMin();
            var max = ImGui.GetItemRectMax();
            var fill = selected ? PaletteColour.AccentViolet : PaletteColour.SurfaceInput;
            var textTop = (min.Y + max.Y - ImGui.GetTextLineHeight()) * 0.5f;
            Paint.Fill(min, max, Interaction.Shade(Palette.Get(fill)), OptionRounding);
            Paint.Text(new Vector2(min.X + padding, textTop), Palette.Get(PaletteColour.TextPrimary), text);

            if (selected && ImGui.IsWindowAppearing())
                ImGui.SetScrollHereY();

            if (clicked)
                ImGui.CloseCurrentPopup();

            return clicked;
        }

        public void Dispose()
        {
            combo.Dispose();
            idScope.Dispose();
        }
    }

    private static float HeightFor(ComboStyle style) => style switch
    {
        ComboStyle.Outlined => Scaled.HeightFor(Tokens.LargeControlHeight),
        ComboStyle.Row => Scaled.HeightFor(RowHeight),
        _ => Scaled.HeightFor(Tokens.ControlHeight),
    };

    private static ImRaii.ComboDisposable BeginList(Vector2 size, ComboStyle style)
    {
        var isOutlined = style == ComboStyle.Outlined;
        var input = Palette.Get(PaletteColour.SurfaceInput);
        var fill = isOutlined ? input : Palette.Get(PaletteColour.SurfaceRaised);
        var rounding = isOutlined ? Tokens.LargeControlRounding : Tokens.ControlRounding;
        var border = isOutlined ? Scaled.Px(Tokens.BorderSize) : 0f;
        var listPadding = Scaled.Px(ListPadding);
        var verticalPadding = (size.Y - ImGui.GetTextLineHeight()) * 0.5f;

        using var colours = FieldStyle.PushColours(fill).Push(ImGuiCol.PopupBg, input);
        using var sizes = ImRaii.PushStyle(ImGuiStyleVar.FramePadding, new Vector2(listPadding.X, verticalPadding))
            .Push(ImGuiStyleVar.WindowPadding, listPadding)
            .Push(ImGuiStyleVar.FrameRounding, Scaled.Px(rounding))
            .Push(ImGuiStyleVar.FrameBorderSize, border);

        ImGui.SetNextItemWidth(size.X);
        return ImRaii.Combo("##combo", "", ComboFlags);
    }

    private static void PaintField(ImDrawListPtr drawList, Vector2 min, Vector2 size, string value, ComboStyle style)
    {
        var padding = Scaled.Px(style == ComboStyle.Outlined ? OutlinedPadding : Tokens.FieldPadding);
        var colour = FieldStyle.ValueColour();
        var caretCentre = CaretCentre(min, size, padding);
        var textPosition = new Vector2(min.X + padding, TextTop(min, size));
        var textWidth = caretCentre.X - Scaled.Px((CaretBox * 0.5f) + ValueGap) - textPosition.X;

        Paint.FittedText(drawList, textPosition, colour, value, textWidth);
        Paint.Icon(drawList, caretCentre, IconSize.Small, FontAwesomeIcon.CaretDown, colour);
    }

    private static void PaintRow(ImDrawListPtr drawList, Vector2 min, Vector2 size, string label, string value)
    {
        var padding = Scaled.Px(Tokens.FieldPadding);
        var labelColour = FieldStyle.ValueColour();
        var valueColour = Interaction.IsDisabled ? labelColour : Palette.Get(PaletteColour.TextSecondary);
        var caretCentre = CaretCentre(min, size, padding);
        var textTop = TextTop(min, size);
        var labelLeft = min.X + padding;
        var valueRight = caretCentre.X - Scaled.Px((CaretBox * 0.5f) + ValueGap);
        var halfWidth = (valueRight - labelLeft) * 0.5f;
        var valueWidth = MathF.Min(ImGui.CalcTextSize(value).X, halfWidth);
        var labelWidth = valueRight - labelLeft - valueWidth - Scaled.Px(ValueGap);

        Paint.FittedText(drawList, new Vector2(labelLeft, textTop), labelColour, label, labelWidth);
        Paint.FittedText(drawList, new Vector2(valueRight - valueWidth, textTop), valueColour, value, valueWidth);
        Paint.Icon(drawList, caretCentre, IconSize.Small, FontAwesomeIcon.CaretDown, valueColour);
    }

    private static Vector2 CaretCentre(Vector2 min, Vector2 size, float padding)
    {
        var x = min.X + size.X - padding - Scaled.Px(CaretBox * 0.5f);
        return new Vector2(x, min.Y + (size.Y * 0.5f));
    }

    private static float TextTop(Vector2 min, Vector2 size) =>
        min.Y + ((size.Y - ImGui.GetTextLineHeight()) * 0.5f);
}
