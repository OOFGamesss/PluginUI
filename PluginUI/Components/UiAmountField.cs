using System;
using System.Globalization;
using System.Numerics;
using System.Text;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface;
using Dalamud.Interface.Utility.Raii;
using PluginUI.Drawing;
using PluginUI.Fonts;
using PluginUI.Theme;

namespace PluginUI.Components;

public static class UiAmountField
{
    private const float StepButtonWidth = 26f;
    private const float MinimumInputWidth = 110f;
    private const float ChipPadding = 9f;
    private const float ChipGap = 4f;
    private const int MaximumTextLength = 32;
    private const double Thousand = 1_000d;
    private const double Million = 1_000_000d;

    private static readonly (string Label, int Amount)[] DefaultQuickAmounts =
    [
        ("+1K", 1_000),
        ("+10K", 10_000),
        ("+100K", 100_000),
        ("+1M", 1_000_000),
    ];

    public static bool Draw(string id, string label, ref int value, int step = 0, bool quickAmounts = false, string tooltip = "") =>
        Draw(id, label, ref value, quickAmounts ? DefaultQuickAmounts : [], step, tooltip);

    public static bool Draw(string id, string label, ref int value, (string Label, int Amount)[] quickAmounts, int step = 0, string tooltip = "")
    {
        using var idScope = ImRaii.PushId(id);
        var edited = value;

        using (ImRaii.Group())
        {
            FieldStyle.DrawLabel(label);

            if (quickAmounts.Length > 0)
                DrawWithChips(ref edited, quickAmounts, step);
            else
                DrawField(ref edited, step, ImGui.GetContentRegionAvail().X);
        }

        UiTooltip.ForLastItem(tooltip);
        if (edited == value)
            return false;

        value = edited;
        return true;
    }

    public static bool DrawQuickAmounts(string id, ref int value)
    {
        using var idScope = ImRaii.PushId(id);
        using var spacing = ImRaii.PushStyle(ImGuiStyleVar.ItemSpacing, new Vector2(Scaled.Px(ChipGap)));
        var edited = value;

        using (ImRaii.Group())
            DrawChips(ref edited, DefaultQuickAmounts);

        if (edited == value)
            return false;

        value = edited;
        return true;
    }

    private static void DrawWithChips(ref int value, (string Label, int Amount)[] quickAmounts, int step)
    {
        var gap = Scaled.Px(ChipGap);
        var available = ImGui.GetContentRegionAvail().X;
        var fieldWidth = available - MeasureChips(quickAmounts) - gap;
        var fitsOnOneLine = fieldWidth >= Scaled.Px(MinimumInputWidth);

        using var spacing = ImRaii.PushStyle(ImGuiStyleVar.ItemSpacing, new Vector2(gap));
        DrawField(ref value, step, fitsOnOneLine ? fieldWidth : available);

        if (fitsOnOneLine)
            ImGui.SameLine();

        DrawChips(ref value, quickAmounts);
    }

    private static void DrawField(ref int value, int step, float availableWidth)
    {
        var width = MathF.Max(availableWidth, 1f);
        var height = Scaled.HeightFor(Tokens.ControlHeight);
        var start = ImGui.GetCursorScreenPos();
        var buttonSize = new Vector2(Scaled.Px(StepButtonWidth), height);
        var buttonsWidth = step > 0 ? buttonSize.X * 2f : 0f;
        Paint.Fill(start, start + new Vector2(width, height), FieldStyle.Fill(), Tokens.ControlRounding);

        DrawInput(ref value, MathF.Max(width - buttonsWidth, 1f), height);
        if (step <= 0)
            return;

        ImGui.SameLine(0f, 0f);
        if (DrawStepButton("##less", FontAwesomeIcon.Minus, buttonSize))
            value = Add(value, -step);

        ImGui.SameLine(0f, 0f);
        if (DrawStepButton("##more", FontAwesomeIcon.Plus, buttonSize))
            value = Add(value, step);
    }

    private static void DrawInput(ref int value, float width, float height)
    {
        using var colours = FieldStyle.PushColours(Vector4.Zero);
        using var sizes = FieldStyle.PushSizes(height);
        var text = value.ToString("N0", CultureInfo.CurrentCulture);

        ImGui.SetNextItemWidth(width);
        if (!ImGui.InputText("##value", ref text, MaximumTextLength))
            return;

        if (TryParse(text, out var parsed))
            value = parsed;
    }

    private static bool DrawStepButton(string id, FontAwesomeIcon icon, Vector2 size)
    {
        var pressed = RepeatButton.Place(id, size);
        var centre = (ImGui.GetItemRectMin() + ImGui.GetItemRectMax()) * 0.5f;
        Paint.Icon(centre, IconSize.Small, icon, StepButtonColour.ForLastItem());
        return pressed;
    }

    private static float MeasureChips((string Label, int Amount)[] quickAmounts)
    {
        using var font = UiFonts.Push(TextSize.Small);
        var width = Scaled.Px(ChipGap) * (quickAmounts.Length - 1);

        foreach (var quickAmount in quickAmounts)
            width += ChipWidth(quickAmount.Label);

        return width;
    }

    private static void DrawChips(ref int value, (string Label, int Amount)[] quickAmounts)
    {
        var height = Scaled.HeightFor(Tokens.ControlHeight);
        var right = ImGui.GetCursorScreenPos().X + ImGui.GetContentRegionAvail().X;
        using var font = UiFonts.Push(TextSize.Small);

        for (var index = 0; index < quickAmounts.Length; index++)
        {
            var quickAmount = quickAmounts[index];
            if (index > 0 && FitsAfterLastItem(quickAmount.Label, right))
                ImGui.SameLine();

            if (DrawChip(quickAmount.Label, height))
                value = Add(value, quickAmount.Amount);
        }
    }

    private static bool DrawChip(string label, float height)
    {
        var clicked = ImGui.InvisibleButton(label, new Vector2(ChipWidth(label), height));
        var min = ImGui.GetItemRectMin();
        var max = ImGui.GetItemRectMax();
        var textColour = Interaction.IsDisabled ? PaletteColour.TextDisabled : PaletteColour.AccentLavender;

        Paint.Fill(min, max, Interaction.Shade(FieldStyle.Fill()), Tokens.ControlRounding);
        Paint.CentredText((min + max) * 0.5f, Palette.Get(textColour), label);
        return clicked;
    }

    private static bool FitsAfterLastItem(string label, float right)
    {
        var left = ImGui.GetItemRectMax().X + Scaled.Px(ChipGap);
        return left + ChipWidth(label) <= right + 1f;
    }

    private static float ChipWidth(string label) =>
        ImGui.CalcTextSize(label).X + Scaled.Px(ChipPadding * 2f);

    private static int Add(int value, int change) => ToWholeAmount((double)value + change);

    private static int ToWholeAmount(double amount) => (int)Math.Clamp(amount, int.MinValue, int.MaxValue);

    private static bool TryParse(string text, out int amount)
    {
        amount = 0;
        var digits = RemoveSeparators(text);
        if (digits.Length == 0)
            return false;

        var multiplier = MultiplierFor(digits[^1]);
        if (multiplier > 1d)
            digits = digits[..^1];

        if (!double.TryParse(digits, NumberStyles.Float, CultureInfo.CurrentCulture, out var parsed) || double.IsNaN(parsed))
            return false;

        amount = ToWholeAmount(parsed * multiplier);
        return true;
    }

    private static double MultiplierFor(char suffix) => char.ToUpperInvariant(suffix) switch
    {
        'K' => Thousand,
        'M' => Million,
        _ => 1d,
    };

    private static string RemoveSeparators(string text)
    {
        var format = CultureInfo.CurrentCulture.NumberFormat;
        var withoutGroups = text.Replace(format.NumberGroupSeparator, "");
        if (format.NumberDecimalSeparator != ",")
            withoutGroups = withoutGroups.Replace(",", "");

        var digits = new StringBuilder(withoutGroups.Length);
        foreach (var character in withoutGroups)
        {
            if (!char.IsWhiteSpace(character))
                digits.Append(character);
        }

        return digits.ToString();
    }
}
