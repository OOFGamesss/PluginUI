using System;
using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Utility.Raii;
using PluginUI.Components;
using PluginUI.Drawing;
using PluginUI.Theme;

namespace PluginUI.Layout;

public static class UiColumns
{
    private const ImGuiTableFlags TableFlags =
        ImGuiTableFlags.SizingStretchProp | ImGuiTableFlags.NoPadOuterX | ImGuiTableFlags.NoSavedSettings;

    public static Scope Begin(string id, ReadOnlySpan<float> weights, float stackBelow = Tokens.StackWidth) =>
        new(id, weights, stackBelow);

    public ref struct Scope : IDisposable
    {
        private readonly ReadOnlySpan<float> weights;
        private readonly ImGuiStoragePtr storage;
        private readonly uint heightKey;
        private readonly ColumnState outer;
        private readonly bool stacked;
        private ImRaii.TableDisposable table;

        internal Scope(string id, ReadOnlySpan<float> weights, float stackBelow)
        {
            this.weights = weights;
            outer = ColumnState.Current;
            storage = ImGui.GetStateStorage();
            using (ImRaii.PushId(id))
                heightKey = ImGui.GetID("##rowHeight");

            var isNarrow = ImGui.GetContentRegionAvail().X < Scaled.Px(stackBelow);
            stacked = isNarrow || !BeginTable(id);

            var rowHeight = stacked ? 0f : storage.GetFloat(heightKey, 0f);
            ColumnState.Current = new ColumnState(0f, rowHeight, 0f, 0f, false);
            StartColumn();
        }

        public readonly void Next()
        {
            FinishColumn();

            if (!stacked)
                ImGui.TableNextColumn();

            StartColumn();
        }

        public readonly void NextBelowLabel()
        {
            Next();

            if (!stacked)
                FieldStyle.ReserveLabel();
        }

        public void Dispose()
        {
            FinishColumn();
            var tallest = ColumnState.Current.TallestColumn;
            ColumnState.Current = outer;

            table.Dispose();
            storage.SetFloat(heightKey, tallest);
        }

        private bool BeginTable(string id)
        {
            var halfGap = ImGui.GetStyle().ItemSpacing.X * 0.5f;
            using var padding = ImRaii.PushStyle(ImGuiStyleVar.CellPadding, new Vector2(halfGap, 0f));

            table = ImRaii.Table(id, weights.Length, TableFlags);
            if (!table.Success)
                return false;

            foreach (var weight in weights)
                SetUpColumn(weight);

            ImGui.TableNextRow();
            ImGui.TableNextColumn();
            return true;
        }

        private static void SetUpColumn(float weight)
        {
            if (weight > 0f)
                ImGui.TableSetupColumn("", ImGuiTableColumnFlags.WidthStretch, weight);
            else
                ImGui.TableSetupColumn("", ImGuiTableColumnFlags.WidthFixed);
        }

        private readonly void StartColumn()
        {
            var fitsContent = !stacked && weights[ImGui.TableGetColumnIndex()] <= 0f;
            ColumnState.Current = ColumnState.Current with
            {
                Top = ImGui.GetCursorScreenPos().Y,
                AddedHeight = 0f,
                FitsContent = fitsContent,
            };
        }

        private static void FinishColumn()
        {
            var state = ColumnState.Current;
            var bottom = ImGui.GetCursorScreenPos().Y - ImGui.GetStyle().ItemSpacing.Y;
            var height = bottom - state.Top - state.AddedHeight;
            var tallest = MathF.Max(state.TallestColumn, height);
            ColumnState.Current = state with { TallestColumn = tallest };
        }
    }
}
