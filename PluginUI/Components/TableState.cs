namespace PluginUI.Components;

internal record struct TableState(float Left, float Right, float ContentHeight, float RowTop, float RowHeight, float CellTop, float TallestCell, int Column)
{
    internal static TableState Current;

    internal static bool IsInRow => Current.RowHeight > 0f;
}
