using System;
using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Utility.Raii;
using PluginUI.Drawing;
using PluginUI.Fonts;
using PluginUI.Theme;

namespace PluginUI.Components;

public static class UiTable
{
    private const float MinimumRowHeight = 33f;
    private const float RowPadding = 5f;
    private const float CellPadding = 8f;
    private const float MinimumStretchWidth = 90f;
    private const ImGuiTableFlags TableFlags =
        ImGuiTableFlags.PadOuterX | ImGuiTableFlags.SizingStretchProp;
    private const ImGuiTableFlags AdjustableFlags =
        ImGuiTableFlags.Resizable | ImGuiTableFlags.Reorderable | ImGuiTableFlags.Hideable
        | ImGuiTableFlags.NoBordersInBody;

    public static Scope Begin(string id, ReadOnlySpan<UiTableColumn> columns, float maximumHeight = 0f, bool adjustable = false) =>
        new(id, columns, maximumHeight, adjustable);

    public ref struct Scope : IDisposable
    {
        private readonly ImGuiStoragePtr storage;
        private readonly uint heightKey;
        private readonly TableState outer;
        private readonly ImRaii.StyleDisposable spacing;
        private ImRaii.TableDisposable table;

        internal Scope(string id, ReadOnlySpan<UiTableColumn> columns, float maximumHeight, bool adjustable)
        {
            outer = TableState.Current;
            storage = ImGui.GetStateStorage();
            using (ImRaii.PushId(id))
                heightKey = ImGui.GetID("##height");

            var limit = Scaled.Px(maximumHeight);
            var scrolls = limit > 0f && storage.GetFloat(heightKey, 0f) > limit;
            var width = MathF.Max(ImGui.GetContentRegionAvail().X, 1f);
            var left = ImGui.GetCursorScreenPos().X;

            table = BeginTable(id, columns.Length, scrolls, adjustable, new Vector2(width, scrolls ? limit : 0f));
            spacing = ImRaii.PushStyle(ImGuiStyleVar.ItemSpacing, new Vector2(Scaled.Px(CellPadding), RowGap()));
            if (!table.Success)
                return;

            if (scrolls)
                width = ImGui.GetWindowContentRegionMax().X;

            TableState.Current = new TableState(left, left + width, 0f, 0f, 0f, 0f, 0f, -1);
            SetUpColumns(columns, width, scrolls, adjustable);
            DrawHeaders(columns, adjustable);
        }

        public readonly bool Success => table.Success;

        public readonly RowScope Row(string id) => new(id, null);

        public readonly RowScope Row(string id, Tone highlight) => new(id, highlight);

        public void Dispose()
        {
            if (table.Success)
                RememberHeight();

            table.Dispose();
            spacing.Dispose();
            TableState.Current = outer;
        }

        private readonly void RememberHeight()
        {
            storage.SetFloat(heightKey, TableState.Current.ContentHeight);
        }
    }

    public readonly ref struct RowScope : IDisposable
    {
        private readonly ImRaii.IdDisposable idScope;
        private readonly ImGuiStoragePtr storage;
        private readonly uint heightKey;
        private readonly uint scaleKey;
        private readonly Tone? highlight;

        internal RowScope(string id, Tone? highlight)
        {
            this.highlight = highlight;
            idScope = ImRaii.PushId(id);
            storage = ImGui.GetStateStorage();
            heightKey = ImGui.GetID("##height");
            scaleKey = ImGui.GetID("##scale");

            var minimum = MathF.Ceiling(Scaled.HeightFor(MinimumRowHeight));
            var height = MathF.Max(storage.GetFloat(heightKey, minimum), minimum);
            ImGui.TableNextRow(ImGuiTableRowFlags.None, height + RowGap());
            TableState.Current = TableState.Current with { RowHeight = height, TallestCell = 0f, Column = -1 };

            var isMeasured = storage.GetFloat(scaleKey, 0f) == Scaled.Px(1f);
            IsHidden = isMeasured && !IsInView(height);
        }

        public bool IsHidden { get; }

        public void NextCell()
        {
            FinishCell();
            ImGui.TableNextColumn();

            var state = TableState.Current;
            var top = MathF.Floor(ImGui.GetCursorScreenPos().Y);
            if (state.Column < 0)
            {
                state = state with { RowTop = top };
                PaintRow(state, highlight);
            }

            var column = state.Column + 1;
            var contentHeight = storage.GetFloat(CellKey(column), 0f);
            var offset = MathF.Max((state.RowHeight - contentHeight) * 0.5f, 0f);
            var cellTop = state.RowTop + MathF.Floor(offset);
            TableState.Current = state with { Column = column, CellTop = cellTop };
            ImGui.SetCursorScreenPos(new Vector2(ImGui.GetCursorScreenPos().X, cellTop));
        }

        public void Text(string text, Tone tone = Tone.Secondary, string tooltip = "")
        {
            NextCell();
            UiText.DrawFitted(text, tone, TextSize.Small);
            UiTooltip.ForLastItem(tooltip);
        }

        public void LaneText(int lane, string text)
        {
            NextCell();
            UiText.DrawLane(lane, text, TextSize.Small);
        }

        public void TextWithBadge(string text, Tone tone, string badge, Tone badgeTone)
        {
            NextCell();

            var badgeSize = UiBadge.MeasureStatus(badge);
            var gap = Scaled.Px(CellPadding);
            using var font = UiFonts.Push(TextSize.Small);

            var textWidth = ImGui.CalcTextSize(text).X;
            var neededWidth = textWidth + gap + badgeSize.X;
            if (neededWidth > ImGui.GetContentRegionAvail().X)
            {
                UiText.DrawFitted(text, tone, TextSize.Small);
                UiBadge.Status(badge, badgeTone);
                return;
            }

            var colour = Interaction.IsDisabled ? Palette.Get(PaletteColour.TextDisabled) : ToneColours.For(tone);
            ImGui.Dummy(new Vector2(neededWidth, badgeSize.Y));

            var min = ImGui.GetItemRectMin();
            var textTop = min.Y + ((badgeSize.Y - ImGui.GetTextLineHeight()) * 0.5f);
            Paint.Text(new Vector2(min.X, textTop), colour, text);
            UiBadge.PaintStatus(new Vector2(min.X + textWidth + gap, min.Y), badgeSize, badge, badgeTone);
        }

        public void Dispose()
        {
            FinishCell();
            var state = TableState.Current;
            var hasCells = state.Column >= 0;
            if (hasCells)
            {
                var needed = state.TallestCell + MathF.Ceiling(Scaled.Px(RowPadding * 2f));
                storage.SetFloat(heightKey, needed);
                storage.SetFloat(scaleKey, Scaled.Px(1f));
            }

            TableState.Current = state with
            {
                ContentHeight = state.ContentHeight + state.RowHeight + RowGap(),
                RowHeight = 0f,
            };
            idScope.Dispose();
        }

        private static bool IsInView(float height)
        {
            var state = TableState.Current;
            var top = ImGuiP.GetCurrentTable().RowPosY1;
            return ImGui.IsRectVisible(new Vector2(state.Left, top), new Vector2(state.Right, top + height));
        }

        private void FinishCell()
        {
            var state = TableState.Current;
            if (state.Column < 0)
                return;

            var bottom = ImGui.GetCursorScreenPos().Y - ImGui.GetStyle().ItemSpacing.Y;
            var height = MathF.Ceiling(MathF.Max(bottom - state.CellTop, 0f));
            storage.SetFloat(CellKey(state.Column), height);
            TableState.Current = state with { TallestCell = MathF.Max(state.TallestCell, height) };
        }

        private static uint CellKey(int column)
        {
            using var columnId = ImRaii.PushId(column);
            return ImGui.GetID("##cell");
        }
    }

    private static float RowGap() => MathF.Round(Scaled.Px(Tokens.RowGap));

    private static ImRaii.TableDisposable BeginTable(string id, int columnCount, bool scrolls, bool adjustable, Vector2 size)
    {
        var flags = adjustable ? TableFlags | AdjustableFlags : TableFlags | ImGuiTableFlags.NoSavedSettings;
        if (scrolls)
            flags |= ImGuiTableFlags.ScrollY;

        var border = Palette.Get(PaletteColour.BorderSubtle);
        using var colours = ImRaii.PushColor(ImGuiCol.TableBorderLight, border)
            .Push(ImGuiCol.TableBorderStrong, border);
        using var padding = ImRaii.PushStyle(ImGuiStyleVar.CellPadding, new Vector2(Scaled.Px(CellPadding), 0f));
        return ImRaii.Table(id, columnCount, flags, size);
    }

    private static void SetUpColumns(ReadOnlySpan<UiTableColumn> columns, float width, bool scrolls, bool adjustable)
    {
        if (scrolls && HasHeaders(columns))
            ImGui.TableSetupScrollFreeze(0, 1);

        var shrink = FixedColumnShrink(columns, width);
        for (var index = 0; index < columns.Length; index++)
        {
            var column = columns[index];
            var name = adjustable ? column.Header : "";
            var flags = index == 0 ? ImGuiTableColumnFlags.NoHide : ImGuiTableColumnFlags.None;

            if (column.Stretches)
                ImGui.TableSetupColumn(name, flags | ImGuiTableColumnFlags.WidthStretch, column.Size);
            else
                ImGui.TableSetupColumn(name, flags | ImGuiTableColumnFlags.WidthFixed, Scaled.Px(column.Size) * shrink);
        }
    }

    private static float FixedColumnShrink(ReadOnlySpan<UiTableColumn> columns, float width)
    {
        var fixedWidth = 0f;
        var stretchWidth = 0f;

        foreach (var column in columns)
        {
            if (column.Stretches)
                stretchWidth += Scaled.Px(MinimumStretchWidth);
            else
                fixedWidth += Scaled.Px(column.Size);
        }

        var paddingWidth = Scaled.Px(CellPadding * 2f) * columns.Length;
        var available = MathF.Max(width - paddingWidth - stretchWidth, 1f);
        if (fixedWidth <= available)
            return 1f;

        return available / fixedWidth;
    }

    private static bool HasHeaders(ReadOnlySpan<UiTableColumn> columns)
    {
        foreach (var column in columns)
        {
            if (column.Header.Length > 0)
                return true;
        }

        return false;
    }

    private static void DrawHeaders(ReadOnlySpan<UiTableColumn> columns, bool adjustable)
    {
        if (!HasHeaders(columns))
            return;

        using var font = UiFonts.Push(TextSize.Micro);
        var height = MathF.Ceiling(ImGui.GetTextLineHeight() + Scaled.Px(Tokens.LabelGap));
        using var background = ImRaii.PushColor(ImGuiCol.TableHeaderBg, Vector4.Zero);
        ImGui.TableNextRow(adjustable ? ImGuiTableRowFlags.Headers : ImGuiTableRowFlags.None, height);

        if (adjustable)
            DrawAdjustableHeaders(columns);
        else
            DrawPlainHeaders(columns);

        TableState.Current = TableState.Current with { ContentHeight = height };
    }

    private static void DrawPlainHeaders(ReadOnlySpan<UiTableColumn> columns)
    {
        var colour = Palette.Get(PaletteColour.TextMuted);
        foreach (var column in columns)
        {
            ImGui.TableNextColumn();
            Paint.FittedText(ImGui.GetCursorScreenPos(), colour, column.Header, ImGui.GetContentRegionAvail().X);
        }
    }

    private static void DrawAdjustableHeaders(ReadOnlySpan<UiTableColumn> columns)
    {
        var raised = Palette.Get(PaletteColour.SurfaceRaised);
        using var colours = ImRaii.PushColor(ImGuiCol.HeaderHovered, raised)
            .Push(ImGuiCol.HeaderActive, Interaction.Pressed(raised))
            .Push(ImGuiCol.Text, Palette.Get(PaletteColour.TextMuted));

        foreach (var column in columns)
        {
            if (ImGui.TableNextColumn())
                ImGui.TableHeader(column.Header);
        }
    }

    private static void PaintRow(TableState state, Tone? highlight)
    {
        var fill = Palette.Get(PaletteColour.SurfaceRaised);
        if (highlight.HasValue)
            fill = Vector4.Lerp(fill, ToneColours.For(highlight.Value), Tokens.SelectedOpacity);

        var min = new Vector2(state.Left, state.RowTop);
        var max = new Vector2(state.Right, state.RowTop + state.RowHeight);
        ImGuiP.TablePushBackgroundChannel();
        Paint.Fill(min, max, fill, Tokens.RowRounding);
        ImGuiP.TablePopBackgroundChannel();
    }
}
