namespace PluginUI.Components;

internal record struct RowState(float Left, float Right, float ContentHeight)
{
    internal static RowState Current;
}
