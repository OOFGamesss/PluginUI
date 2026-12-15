using System;
using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Utility.Raii;
using PluginUI.Drawing;
using PluginUI.Theme;

namespace PluginUI.Layout;

public static class UiList
{
    public static Scope Begin()
    {
        var group = ImRaii.Group();
        var rowSpacing = Scaled.Px(new Vector2(Tokens.ControlGap, Tokens.RowGap));
        var spacing = ImRaii.PushStyle(ImGuiStyleVar.ItemSpacing, rowSpacing);
        return new Scope(group, spacing);
    }

    public readonly ref struct Scope : IDisposable
    {
        private readonly ImRaii.GroupDisposable group;
        private readonly ImRaii.StyleDisposable spacing;

        internal Scope(ImRaii.GroupDisposable group, ImRaii.StyleDisposable spacing)
        {
            this.group = group;
            this.spacing = spacing;
        }

        public void Dispose()
        {
            spacing.Dispose();
            group.Dispose();
        }
    }
}
