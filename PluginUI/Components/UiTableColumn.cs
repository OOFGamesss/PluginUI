namespace PluginUI.Components;

public readonly record struct UiTableColumn
{
    private UiTableColumn(string header, float size, bool stretches)
    {
        Header = header;
        Size = size;
        Stretches = stretches;
    }

    internal string Header { get; }

    internal float Size { get; }

    internal bool Stretches { get; }

    public static UiTableColumn Fixed(string header, float width) => new(header, width, false);

    public static UiTableColumn Stretch(string header, float weight = 1f) => new(header, weight, true);
}
