using System;
using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Utility.Raii;
using PluginUI.Drawing;
using PluginUI.Theme;

namespace PluginUI.Layout;

public static class UiScrollArea
{
    public static Scope Begin(string id, float height) => new(id, height, false);

    internal static Scope BeginFullWidth(string id, float height) => new(id, height, true);

    public ref struct Scope : IDisposable
    {
        private readonly ImGuiStoragePtr storage;
        private readonly uint scrollKey;
        private readonly ImRaii.StyleDisposable? spacing;
        private ImRaii.ChildDisposable child;

        internal Scope(string id, float height, bool keepsFullWidth)
        {
            storage = ImGui.GetStateStorage();
            using (ImRaii.PushId(id))
                scrollKey = ImGui.GetID("##scrolls");

            var gutter = Scaled.Px(Tokens.ScrollbarSize);
            var scrolls = storage.GetBool(scrollKey, false);
            var width = ImGui.GetContentRegionAvail().X + gutter;
            if (!scrolls)
                width += gutter;
            else if (keepsFullWidth)
                width += gutter * 2f;

            var cursor = ImGui.GetCursorScreenPos();
            ImGui.SetCursorScreenPos(new Vector2(cursor.X - gutter, cursor.Y));

            var size = new Vector2(MathF.Max(width, 1f), Scaled.Px(height));
            using (ImRaii.PushStyle(ImGuiStyleVar.WindowPadding, new Vector2(gutter, 0f)))
                child = ImRaii.Child(id, size, false, ImGuiWindowFlags.AlwaysUseWindowPadding);

            spacing = ImRaii.PushStyle(ImGuiStyleVar.ItemSpacing, Scaled.Px(new Vector2(Tokens.ControlGap, Tokens.RowGap)));
        }

        public readonly bool Success => child.Success;

        public void Dispose()
        {
            if (child.Success)
                storage.SetBool(scrollKey, ImGui.GetScrollMaxY() > 0f);

            spacing?.Dispose();
            child.Dispose();
        }
    }
}
