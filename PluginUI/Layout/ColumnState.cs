namespace PluginUI.Layout;

internal record struct ColumnState(float Top, float RowHeight, float AddedHeight, float TallestColumn, bool FitsContent)
{
    internal static ColumnState Current;
}
