namespace PluginUI.Components;

internal record struct TilesState(
    int Columns,
    int Index,
    int Row,
    bool IsMeasured,
    bool IsRowMeasured,
    float RowTop,
    float RowHeight,
    float TallestTile,
    float ContentHeight)
{
    internal static TilesState Current;
}
