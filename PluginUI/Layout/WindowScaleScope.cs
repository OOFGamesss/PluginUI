using System;
using PluginUI.Drawing;

namespace PluginUI.Layout;

internal readonly ref struct WindowScaleScope : IDisposable
{
    private readonly WindowScale outer;

    internal WindowScaleScope(WindowScale scale)
    {
        outer = Scaled.Window;
        Scaled.Window = scale;
    }

    public void Dispose() => Scaled.Window = outer;
}
