using System;
using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface;
using Dalamud.Interface.Utility.Raii;
using PluginUI.Drawing;
using PluginUI.Fonts;
using PluginUI.Theme;

namespace PluginUI.Components;

public static class UiRow
{
    private const float MinimumHeight = 33f;
    private const float SidePadding = 10f;
    private const float VerticalPadding = 8f;
    private const float ItemGap = 8f;
    private const float DotSize = 9f;
    private const float IconBox = 16f;
    private const float ActionBox = 21f;

    public static Scope Begin(string id) => new(id, false, false);

    public static Scope BeginButton(string id, bool selected = false) => new(id, true, selected);

    public static void DrawHeader(string cell, float cellWidth, string text)
    {
        using var font = UiFonts.Push(TextSize.Micro);

        var width = MathF.Max(ImGui.GetContentRegionAvail().X, 1f);
        ImGui.Dummy(new Vector2(width, ImGui.GetTextLineHeight()));

        var min = ImGui.GetItemRectMin();
        var cellLeft = min.X + Scaled.Px(SidePadding);
        var textLeft = cellLeft + Scaled.Px(cellWidth + ItemGap);
        var textWidth = ImGui.GetItemRectMax().X - Scaled.Px(SidePadding) - textLeft;
        var colour = Palette.Get(PaletteColour.TextMuted);
        Paint.FittedText(new Vector2(cellLeft, min.Y), colour, cell, Scaled.Px(cellWidth));
        Paint.FittedText(new Vector2(textLeft, min.Y), colour, text, textWidth);
    }

    public ref struct Scope : IDisposable
    {
        private readonly ImRaii.IdDisposable idScope;
        private readonly ImGuiStoragePtr storage;
        private readonly uint heightKey;
        private readonly Vector2 min;
        private readonly Vector2 max;

        internal Scope(string id, bool isButton, bool selected)
        {
            idScope = ImRaii.PushId(id);
            storage = ImGui.GetStateStorage();
            heightKey = ImGui.GetID("##height");

            var height = storage.GetFloat(heightKey, Scaled.HeightFor(MinimumHeight));
            var width = MathF.Max(ImGui.GetContentRegionAvail().X, 1f);
            min = ImGui.GetCursorScreenPos();
            max = min + new Vector2(width, height);

            var fill = RowFill(selected);
            if (isButton)
            {
                IsClicked = ImGui.InvisibleButton("##row", max - min);
                ImGui.SetItemAllowOverlap();
                fill = Interaction.Shade(fill);
            }

            Paint.Fill(min, max, fill, Tokens.RowRounding);

            var padding = Scaled.Px(SidePadding);
            RowState.Current = new RowState(min.X + padding, max.X - padding, Scaled.HeightFor(MinimumHeight));
        }

        public readonly bool IsClicked { get; }

        public readonly void Dot(Tone tone, string tooltip = "")
        {
            var size = new Vector2(Scaled.Px(DotSize));
            var position = new Vector2(TakeLeft(size.X), CentreY - (size.Y * 0.5f));
            ImGui.SetCursorScreenPos(position);
            ImGui.Dummy(size);
            Paint.Dot(position + (size * 0.5f), DotSize, ToneColours.For(tone));
            UiTooltip.ForLastItem(tooltip);
        }

        public readonly void Letter(string letter, Tone tone, string tooltip)
        {
            var size = ImGui.CalcTextSize(letter);
            var position = new Vector2(TakeLeft(size.X), CentreY - (size.Y * 0.5f));
            ImGui.SetCursorScreenPos(position);
            ImGui.Dummy(size);
            Paint.Text(position, ToneColours.For(tone), letter);
            UiTooltip.ForLastItem(tooltip);
        }

        public readonly void Cell(string text, float width, Tone tone)
        {
            using var font = UiFonts.Push(TextSize.Small);

            var cellWidth = Scaled.Px(width);
            var position = new Vector2(TakeLeft(cellWidth), CentreY - (ImGui.GetTextLineHeight() * 0.5f));
            Paint.FittedText(position, ColourFor(tone), text, cellWidth);
        }

        public readonly void Value(string text, Tone tone, string tooltip = "")
        {
            Vector2 size;
            Vector2 position;

            using (UiFonts.Push(TextSize.Small))
            {
                size = ImGui.CalcTextSize(text);
                position = new Vector2(TakeRight(size.X), CentreY - (size.Y * 0.5f));
                Paint.Text(position, ColourFor(tone), text);
            }

            if (tooltip.Length == 0)
                return;

            ImGui.SetCursorScreenPos(position);
            ImGui.Dummy(size);
            UiTooltip.ForLastItem(tooltip);
        }

        public readonly void Icon(FontAwesomeIcon icon, Tone tone, string tooltip)
        {
            var size = new Vector2(Scaled.Px(IconBox));
            var position = new Vector2(TakeRight(size.X), CentreY - (size.Y * 0.5f));
            ImGui.SetCursorScreenPos(position);
            ImGui.Dummy(size);
            Paint.Icon(position + (size * 0.5f), IconSize.Small, icon, ColourFor(tone));
            UiTooltip.ForLastItem(tooltip);
        }

        public readonly bool Action(string id, FontAwesomeIcon icon, string tooltip)
        {
            var size = Scaled.Px(ActionBox);
            var position = new Vector2(TakeRight(size), CentreY - (size * 0.5f));
            if (icon == FontAwesomeIcon.None)
                return false;

            return DrawAction(id, position, icon, tooltip);
        }

        public readonly RowAction StackedActions(
            string id,
            FontAwesomeIcon topIcon,
            string topTooltip,
            FontAwesomeIcon bottomIcon,
            string bottomTooltip)
        {
            using var stackId = ImRaii.PushId(id);

            var size = Scaled.Px(ActionBox);
            var left = TakeRight(size);
            ReserveHeight(size * 2f);

            var topClicked = DrawAction("##top", new Vector2(left, CentreY - size), topIcon, topTooltip);
            var bottomClicked = DrawAction("##bottom", new Vector2(left, CentreY), bottomIcon, bottomTooltip);
            if (topClicked)
                return RowAction.Top;

            return bottomClicked ? RowAction.Bottom : RowAction.None;
        }

        public readonly void Text(string text, Tone tone)
        {
            using var font = UiFonts.Push(TextSize.Small);

            var state = RowState.Current;
            var width = MathF.Max(state.Right - state.Left, 1f);
            var height = ImGui.CalcTextSize(text, false, width).Y;
            Paint.WrappedText(new Vector2(state.Left, CentreY - (height * 0.5f)), ColourFor(tone), text, width);
            ReserveHeight(height);
        }

        public readonly void FittedText(string text, Tone tone, string tooltip = "")
        {
            var state = RowState.Current;
            var width = MathF.Max(state.Right - state.Left, 1f);

            using (UiFonts.Push(TextSize.Small))
            {
                var size = new Vector2(width, ImGui.GetTextLineHeight());
                var position = new Vector2(state.Left, CentreY - (size.Y * 0.5f));
                ImGui.SetCursorScreenPos(position);
                ImGui.Dummy(size);
                Paint.FittedText(position, ColourFor(tone), text, width);
            }

            UiTooltip.ForLastItem(tooltip);
        }

        public void Dispose()
        {
            storage.SetFloat(heightKey, RowState.Current.ContentHeight);
            ImGui.SetCursorScreenPos(min);
            ImGui.Dummy(max - min);
            idScope.Dispose();
        }

        private readonly float CentreY => (min.Y + max.Y) * 0.5f;

        private static Vector4 RowFill(bool selected)
        {
            var fill = Palette.Get(PaletteColour.SurfaceRaised);
            if (!selected)
                return fill;

            return Vector4.Lerp(fill, Palette.Get(PaletteColour.SurfaceSelected), Tokens.SelectedOpacity);
        }

        private static float TakeLeft(float width)
        {
            var state = RowState.Current;
            RowState.Current = state with { Left = state.Left + width + Scaled.Px(ItemGap) };
            return state.Left;
        }

        private static float TakeRight(float width)
        {
            var state = RowState.Current;
            var left = state.Right - width;
            RowState.Current = state with { Right = left - Scaled.Px(ItemGap) };
            return left;
        }

        private static void ReserveHeight(float contentHeight)
        {
            var state = RowState.Current;
            var needed = contentHeight + Scaled.Px(VerticalPadding * 2f);
            RowState.Current = state with { ContentHeight = MathF.Max(state.ContentHeight, needed) };
        }

        private static bool DrawAction(string id, Vector2 position, FontAwesomeIcon icon, string tooltip)
        {
            using var actionId = ImRaii.PushId(id);

            var size = new Vector2(Scaled.Px(ActionBox));
            ImGui.SetCursorScreenPos(position);
            var clicked = ImGui.InvisibleButton("##action", size);
            var colour = Interaction.IsDisabled
                ? Palette.Get(PaletteColour.TextDisabled)
                : Interaction.Shade(Palette.Get(PaletteColour.AccentLavender));

            if (ImGui.IsItemHovered())
                Paint.Fill(position, position + size, Interaction.Hovered(Palette.Get(PaletteColour.SurfaceRaised)), Tokens.RowRounding);

            Paint.Icon(position + (size * 0.5f), IconSize.Small, icon, colour);
            UiTooltip.ForLastItem(tooltip);
            return clicked;
        }

        private static Vector4 ColourFor(Tone tone) =>
            Interaction.IsDisabled ? Palette.Get(PaletteColour.TextDisabled) : ToneColours.For(tone);
    }
}
