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

        public readonly bool Option(string text, bool selected, string detail = "")
        {
            using var optionId = ImRaii.PushId(text);
            using var spacing = ImRaii.PushStyle(ImGuiStyleVar.ItemSpacing, Vector2.Zero);

            var padding = Scaled.Px(OptionPadding);
            var hasDetail = detail.Length > 0;
            var naturalWidth = ImGui.CalcTextSize(text).X + (padding * 2f);
            var available = MathF.Max(ImGui.GetContentRegionAvail().X, 1f);
            var width = hasDetail ? available : MathF.Max(naturalWidth, available);
            var clicked = ImGui.InvisibleButton("##option", new Vector2(width, Scaled.HeightFor(OptionHeight)));

            var min = ImGui.GetItemRectMin();
            var max = ImGui.GetItemRectMax();
            var fill = selected ? PaletteColour.AccentViolet : PaletteColour.SurfaceInput;
            var textTop = (min.Y + max.Y - ImGui.GetTextLineHeight()) * 0.5f;
            var textColour = Interaction.IsDisabled ? PaletteColour.TextDisabled : PaletteColour.TextPrimary;
            Paint.Fill(min, max, Interaction.Shade(Palette.Get(fill)), OptionRounding);
            var textPosition = new Vector2(min.X + padding, textTop);
            if (hasDetail)
                PaintOptionWithDetail(textPosition, max.X - padding, Palette.Get(textColour), text, detail);
            else
                Paint.Text(textPosition, Palette.Get(textColour), text);

            if (selected && ImGui.IsWindowAppearing())
                ImGui.SetScrollHereY();

            if (clicked)
                ImGui.CloseCurrentPopup();

            return clicked;
        }

        internal readonly bool OptionWithAction(string text, bool selected, FontAwesomeIcon icon, Tone iconTone, string iconTooltip, out bool iconClicked)
        {
            using var optionId = ImRaii.PushId(text);
            using var spacing = ImRaii.PushStyle(ImGuiStyleVar.ItemSpacing, Vector2.Zero);

            var height = Scaled.HeightFor(OptionHeight);
            var width = MathF.Max(ImGui.GetContentRegionAvail().X - height, 1f);
            var clicked = ImGui.InvisibleButton("##option", new Vector2(width, height));
            PaintActionOption(text, selected);
            if (clicked)
                ImGui.CloseCurrentPopup();

            ImGui.SameLine(0f, 0f);
            iconClicked = DrawOptionAction(height, icon, iconTone, iconTooltip);
            return clicked;
        }

        public void Dispose()
        {
            combo.Dispose();
            idScope.Dispose();
        }
    }

    internal static bool DrawTickOption(string text, bool selected)
    {
        using var spacing = ImRaii.PushStyle(ImGuiStyleVar.ItemSpacing, Vector2.Zero);

        var padding = Scaled.Px(OptionPadding);
        var boxSize = Scaled.Px(Tokens.CheckboxSize);
        var textOffset = padding + boxSize + Scaled.Px(ValueGap);
        var naturalWidth = textOffset + ImGui.CalcTextSize(text).X + padding;
        var width = MathF.Max(naturalWidth, ImGui.GetContentRegionAvail().X);
        var clicked = ImGui.InvisibleButton("##option", new Vector2(width, Scaled.HeightFor(OptionHeight)));

        var min = ImGui.GetItemRectMin();
        var max = ImGui.GetItemRectMax();
        var centreY = (min.Y + max.Y) * 0.5f;
        var textTop = centreY - (ImGui.GetTextLineHeight() * 0.5f);
        var textColour = Interaction.IsDisabled ? PaletteColour.TextDisabled : PaletteColour.TextPrimary;
        Paint.Fill(min, max, Interaction.Shade(Palette.Get(PaletteColour.SurfaceInput)), OptionRounding);
        UiCheckbox.PaintBox(new Vector2(min.X + padding, centreY - (boxSize * 0.5f)), boxSize, selected);
        Paint.Text(new Vector2(min.X + textOffset, textTop), Palette.Get(textColour), text);
        return clicked;
    }

    private static void PaintActionOption(string text, bool selected)
    {
        var min = ImGui.GetItemRectMin();
        var max = ImGui.GetItemRectMax();
        var padding = Scaled.Px(OptionPadding);
        var fill = selected ? PaletteColour.AccentViolet : PaletteColour.SurfaceInput;
        var textTop = (min.Y + max.Y - ImGui.GetTextLineHeight()) * 0.5f;
        var textWidth = max.X - min.X - padding;

        Paint.Fill(min, max, Interaction.Shade(Palette.Get(fill)), OptionRounding);
        Paint.FittedText(new Vector2(min.X + padding, textTop), Palette.Get(PaletteColour.TextPrimary), text, textWidth);
        if (!Paint.Fits(text, textWidth))
            UiTooltip.ForLastItem(text);

        if (selected && ImGui.IsWindowAppearing())
            ImGui.SetScrollHereY();
    }

    private static bool DrawOptionAction(float size, FontAwesomeIcon icon, Tone tone, string tooltip)
    {
        var clicked = ImGui.InvisibleButton("##action", new Vector2(size));
        var min = ImGui.GetItemRectMin();
        var max = ImGui.GetItemRectMax();
        Paint.Fill(min, max, Interaction.Shade(Palette.Get(PaletteColour.SurfaceInput)), OptionRounding);
        Paint.Icon((min + max) * 0.5f, IconSize.Small, icon, ToneColours.For(tone));
        UiTooltip.ForLastItem(tooltip);
        return clicked;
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
        var fill = isOutlined ? input : FieldStyle.Fill();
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

    private static void PaintOptionWithDetail(Vector2 position, float right, Vector4 colour, string text, string detail)
    {
        var lineHeight = ImGui.GetTextLineHeight();
        float detailLeft;

        using (UiFonts.Push(TextSize.Small))
        {
            var detailSize = ImGui.CalcTextSize(detail);
            var detailTop = position.Y + ((lineHeight - detailSize.Y) * 0.5f);
            detailLeft = right - detailSize.X;
            Paint.Text(new Vector2(detailLeft, detailTop), Palette.Get(PaletteColour.TextMuted), detail);
        }

        var textWidth = detailLeft - Scaled.Px(ValueGap) - position.X;
        Paint.FittedText(position, colour, text, textWidth);
        if (!Paint.Fits(text, textWidth))
            UiTooltip.ForLastItem(text);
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
