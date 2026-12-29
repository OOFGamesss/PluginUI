using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Utility.Raii;
using Dalamud.Interface.Windowing;
using PluginUI.Fonts;

namespace PluginUI.Layout;

public abstract class UiWindow : Window
{
    private const ImGuiWindowFlags FixedFlags = ImGuiWindowFlags.NoScrollbar | ImGuiWindowFlags.NoScrollWithMouse;

    private readonly WindowScale scale;
    private ImRaii.ColorDisposable? frameColours;

    protected UiWindow(string name, ImGuiWindowFlags flags = ImGuiWindowFlags.None, WindowScale scale = WindowScale.Normal)
        : base(name, flags | FixedFlags)
    {
        this.scale = scale;

        if (scale == WindowScale.Compact)
            UiFonts.RequireCompact();
    }

    public override void PreDraw() => frameColours = WindowStyle.PushFrameColours();

    public override void PostDraw() => frameColours?.Dispose();

    public sealed override void Draw()
    {
        var min = WindowArea.Min;
        var max = WindowArea.Max;

        using var scaling = new WindowScaleScope(scale);
        using var font = UiFonts.Push(TextSize.Body);
        using var colours = WindowStyle.PushColours();
        using var sizes = WindowStyle.PushSizes();
        using var clip = ImRaii.PushClipRect(min, max, false);
        ImGui.SetCursorScreenPos(min);
        DrawContents();
    }

    protected abstract void DrawContents();
}
