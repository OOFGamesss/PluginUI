using System;
using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface;
using Dalamud.Interface.Utility.Raii;
using PluginUI.Drawing;
using PluginUI.Fonts;
using PluginUI.Layout;
using PluginUI.Theme;

namespace PluginUI.Components;

public static class UiTiles
{
    private const float MinimumTileHeight = 33f;
    private const float SidePadding = 8f;
    private const float VerticalPadding = 5f;
    private const float ActionInset = 4f;
    private const ImGuiTableFlags TableFlags =
        ImGuiTableFlags.PadOuterX | ImGuiTableFlags.SizingStretchSame | ImGuiTableFlags.NoSavedSettings;

    public static Scope Begin(string id, float minimumWidth, int mostColumns, string label = "", float maximumHeight = 0f) =>
        new(id, minimumWidth, mostColumns, label, maximumHeight);

    public ref struct Scope : IDisposable
    {
        private readonly ImRaii.IdDisposable idScope;
        private readonly ImGuiStoragePtr outerStorage;
        private readonly uint heightKey;
        private readonly uint scaleKey;
        private readonly TilesState outer;
        private readonly bool scrolls;
        private readonly ImGuiStoragePtr storage;
        private readonly ImRaii.StyleDisposable? spacing;
        private UiScrollArea.Scope scrollArea;
        private ImRaii.TableDisposable table;

        internal Scope(string id, float minimumWidth, int mostColumns, string label, float maximumHeight)
        {
            idScope = ImRaii.PushId(id);
            FieldStyle.DrawLabel(label);

            outer = TilesState.Current;
            outerStorage = ImGui.GetStateStorage();
            heightKey = ImGui.GetID("##height");
            scaleKey = ImGui.GetID("##scale");

            var columns = CountColumns(minimumWidth, mostColumns);
            var limit = Scaled.Px(maximumHeight);
            scrolls = limit > 0f && outerStorage.GetFloat(heightKey, 0f) > limit;
            if (scrolls)
            {
                scrollArea = UiScrollArea.BeginFullWidth("scroll", maximumHeight);
                if (!scrollArea.Success)
                    return;
            }

            storage = ImGui.GetStateStorage();
            table = BeginTable(columns);
            if (!table.Success)
                return;

            spacing = ImRaii.PushStyle(ImGuiStyleVar.ItemSpacing, new Vector2(Scaled.Px(SidePadding), Gap()));
            var isMeasured = outerStorage.GetFloat(scaleKey, 0f) == Scaled.Px(1f);
            TilesState.Current = new TilesState(columns, 0, -1, isMeasured, false, 0f, 0f, 0f, 0f);
        }

        public readonly bool Success => table.Success;

        public readonly TileScope Tile(string id) => new(storage, id, null);

        public readonly TileScope Tile(string id, Tone highlight) => new(storage, id, highlight);

        public void Dispose()
        {
            if (table.Success)
            {
                FinishRow(storage);
                outerStorage.SetFloat(heightKey, TilesState.Current.ContentHeight);
                outerStorage.SetFloat(scaleKey, Scaled.Px(1f));
                TilesState.Current = outer;
            }

            spacing?.Dispose();
            table.Dispose();
            if (scrolls)
                scrollArea.Dispose();

            idScope.Dispose();
        }
    }

    public readonly ref struct TileScope : IDisposable
    {
        private readonly ImRaii.IdDisposable idScope;
        private readonly ImGuiStoragePtr storage;
        private readonly uint contentKey;
        private readonly Vector2 min;
        private readonly Vector2 max;
        private readonly Vector2 contentStart;

        internal TileScope(ImGuiStoragePtr storage, string id, Tone? highlight)
        {
            this.storage = storage;

            var isFirstInRow = TilesState.Current.Index % TilesState.Current.Columns == 0;
            if (isFirstInRow)
                StartRow(storage);

            ImGui.TableNextColumn();
            idScope = ImRaii.PushId(id);
            contentKey = ImGui.GetID("##content");

            var state = TilesState.Current;
            var cursor = ImGui.GetCursorScreenPos();
            var rowTop = isFirstInRow ? MathF.Floor(cursor.Y) : state.RowTop;
            TilesState.Current = state with { Index = state.Index + 1, RowTop = rowTop };

            var padding = Scaled.Px(SidePadding);
            min = new Vector2(cursor.X - padding, rowTop);
            max = new Vector2(cursor.X + ImGui.GetContentRegionAvail().X + padding, rowTop + state.RowHeight);

            var spareHeight = state.RowHeight - storage.GetFloat(contentKey, 0f);
            var offset = MathF.Floor(MathF.Max(spareHeight * 0.5f, 0f));
            contentStart = new Vector2(cursor.X, rowTop + offset);

            IsHidden = state.IsRowMeasured && !ImGui.IsRectVisible(min, max);
            if (!IsHidden)
                PaintTile(min, max, highlight);

            ImGui.SetCursorScreenPos(contentStart);
        }

        public bool IsHidden { get; }

        public bool Action(string id, FontAwesomeIcon icon, string tooltip)
        {
            var size = PlainIconButton.ScaledSize;
            var left = max.X - Scaled.Px(ActionInset) - size;
            var top = (min.Y + max.Y - size) * 0.5f;
            var clicked = PlainIconButton.Draw(id, new Vector2(left, top), icon, tooltip);

            ImGui.SetCursorScreenPos(contentStart);
            return clicked;
        }

        public void Text(string text, Tone tone = Tone.Secondary, string tooltip = "")
        {
            float textWidth;
            using (UiFonts.Push(TextSize.Small))
                textWidth = ImGui.CalcTextSize(text).X;

            var spareWidth = ImGui.GetContentRegionAvail().X - textWidth;
            if (spareWidth > 0f)
                ImGui.SetCursorPosX(ImGui.GetCursorPosX() + MathF.Round(spareWidth * 0.5f));

            UiText.DrawFitted(text, tone, TextSize.Small);
            UiTooltip.ForLastItem(tooltip);
        }

        public void Dispose()
        {
            if (!IsHidden)
                RememberHeight();

            idScope.Dispose();
        }

        private void RememberHeight()
        {
            var bottom = ImGui.GetCursorScreenPos().Y - ImGui.GetStyle().ItemSpacing.Y;
            var height = MathF.Ceiling(MathF.Max(bottom - contentStart.Y, 0f));
            storage.SetFloat(contentKey, height);

            var state = TilesState.Current;
            TilesState.Current = state with { TallestTile = MathF.Max(state.TallestTile, height) };
        }
    }

    private static float Gap() => MathF.Round(Scaled.Px(Tokens.RowGap));

    private static int CountColumns(float minimumWidth, int mostColumns)
    {
        var gap = Gap();
        var available = ImGui.GetContentRegionAvail().X + gap;
        var needed = Scaled.Px(minimumWidth) + gap;
        var fitting = (int)(available / needed);
        return Math.Clamp(fitting, 1, Math.Max(mostColumns, 1));
    }

    private static ImRaii.TableDisposable BeginTable(int columns)
    {
        var gap = Gap();
        var width = MathF.Max(ImGui.GetContentRegionAvail().X, 1f) + gap;
        ImGui.SetCursorPosX(ImGui.GetCursorPosX() - (gap * 0.5f));

        var cellPadding = new Vector2(Scaled.Px(SidePadding) + (gap * 0.5f), 0f);
        using var padding = ImRaii.PushStyle(ImGuiStyleVar.CellPadding, cellPadding);
        return ImRaii.Table("tiles", columns, TableFlags, new Vector2(width, 0f));
    }

    private static void StartRow(ImGuiStoragePtr storage)
    {
        FinishRow(storage);

        var state = TilesState.Current;
        var row = state.Row + 1;
        var storedHeight = storage.GetFloat(RowKey(row), 0f);
        var minimum = MathF.Ceiling(Scaled.HeightFor(MinimumTileHeight));
        var height = MathF.Max(storedHeight, minimum);

        ImGui.TableNextRow(ImGuiTableRowFlags.None, height + Gap());
        TilesState.Current = state with
        {
            Row = row,
            IsRowMeasured = state.IsMeasured && storedHeight > 0f,
            RowHeight = height,
            TallestTile = 0f,
            ContentHeight = state.ContentHeight + height + Gap(),
        };
    }

    private static void FinishRow(ImGuiStoragePtr storage)
    {
        var state = TilesState.Current;
        var hasDrawn = state.Row >= 0 && state.TallestTile > 0f;
        if (!hasDrawn)
            return;

        var padding = MathF.Ceiling(Scaled.Px(VerticalPadding * 2f));
        storage.SetFloat(RowKey(state.Row), state.TallestTile + padding);
    }

    private static uint RowKey(int row)
    {
        using var rowId = ImRaii.PushId(row);
        return ImGui.GetID("##row");
    }

    private static void PaintTile(Vector2 min, Vector2 max, Tone? highlight)
    {
        var fill = Palette.Get(PaletteColour.SurfaceRaised);
        if (highlight.HasValue)
            fill = Vector4.Lerp(fill, ToneColours.For(highlight.Value), Tokens.SelectedOpacity);

        Paint.Fill(min, max, fill, Tokens.RowRounding);
    }
}
