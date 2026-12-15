using System;
using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Utility;
using Dalamud.Interface.Utility.Raii;
using PluginUI.Drawing;
using PluginUI.Theme;

namespace PluginUI.Layout;

public static class UiPage
{
    private const float MinimumPadding = 4f;

    public static Scope Begin(string id, string title, string subtitle, string badge = "", Tone badgeTone = Tone.Muted)
    {
        var min = ImGui.GetCursorScreenPos();
        var max = WindowArea.Max;
        var designWidth = (max.X - min.X) / ImGuiHelpers.GlobalScale;
        var margin = Tokens.PageMargin(designWidth);
        var headerBottom = PageHeader.Draw(min, max.X, Scaled.Px(margin), title, subtitle, badge, badgeTone);

        var padding = MathF.Max(margin - Tokens.PageEdge - Tokens.ScrollbarSize, MinimumPadding);
        var bodyMin = new Vector2(min.X + Scaled.Px(margin - padding), headerBottom);
        var bodyMax = max - new Vector2(Scaled.Px(Tokens.PageEdge));
        var bodySize = Vector2.Max(bodyMax - bodyMin, Vector2.One);

        ImGui.SetCursorScreenPos(bodyMin);
        return new Scope(id, bodySize, Scaled.Px(new Vector2(padding, Tokens.PageTop)));
    }

    public ref struct Scope : IDisposable
    {
        private const ImGuiWindowFlags ChildFlags =
            ImGuiWindowFlags.AlwaysUseWindowPadding | ImGuiWindowFlags.AlwaysVerticalScrollbar;

        private readonly ImGuiStoragePtr storage;
        private readonly uint scrollKey;
        private readonly ImRaii.StyleDisposable? spacing;
        private ImRaii.ChildDisposable child;

        internal Scope(string id, Vector2 size, Vector2 padding)
        {
            storage = ImGui.GetStateStorage();
            using (ImRaii.PushId(id))
                scrollKey = ImGui.GetID("##scrolls");

            var scrolls = storage.GetBool(scrollKey, false);
            using (WindowStyle.HideScrollbar(!scrolls))
            using (ImRaii.PushStyle(ImGuiStyleVar.WindowPadding, padding))
                child = ImRaii.Child(id, size, false, ChildFlags);

            spacing = ImRaii.PushStyle(ImGuiStyleVar.ItemSpacing, Scaled.Px(new Vector2(Tokens.SectionGap)));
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
