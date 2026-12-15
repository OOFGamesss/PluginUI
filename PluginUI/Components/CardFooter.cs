using System;
using Dalamud.Bindings.ImGui;
using PluginUI.Layout;

namespace PluginUI.Components;

public readonly ref struct CardFooter : IDisposable
{
    private readonly ImGuiStoragePtr storage;
    private readonly uint heightKey;
    private readonly float top;

    internal CardFooter(string id)
    {
        storage = ImGui.GetStateStorage();
        heightKey = ImGui.GetID(id);

        var contentBottom = MathF.Ceiling(ImGui.GetCursorPosY());
        ImGui.SetCursorPosY(contentBottom);

        var height = storage.GetFloat(heightKey, 0f);
        var spare = MathF.Floor(ImGui.GetContentRegionAvail().Y - height);
        if (spare > 0f)
        {
            ImGui.SetCursorPosY(contentBottom + spare);
            var state = ColumnState.Current;
            ColumnState.Current = state with { AddedHeight = state.AddedHeight + spare };
        }

        top = ImGui.GetCursorPosY();
    }

    public void Dispose()
    {
        var bottom = ImGui.GetCursorPosY() - ImGui.GetStyle().ItemSpacing.Y;
        var height = MathF.Ceiling(bottom - top);
        storage.SetFloat(heightKey, MathF.Max(height, 0f));
    }
}
