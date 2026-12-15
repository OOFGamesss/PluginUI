using System;
using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface;
using Dalamud.Interface.Utility.Raii;
using PluginUI.Drawing;
using PluginUI.Fonts;
using PluginUI.Layout;
using PluginUI.Theme;

namespace PluginUI.Components;

public static class UiDisclosure
{
    private const float ArrowBox = 16f;
    private const float ArrowGap = 8f;
    private const float ContentGap = 8f;

    private static readonly Vector2 Padding = new(14f, 11f);

    public static Scope Begin(string id, string title) => new(id, title);

    public ref struct Scope : IDisposable
    {
        private readonly bool isOpen;
        private ContentPanel panel;

        internal Scope(string id, string title)
        {
            var storage = ImGui.GetStateStorage();
            uint openKey;
            using (ImRaii.PushId(id))
                openKey = ImGui.GetID("##open");

            isOpen = storage.GetBool(openKey, false);
            var fill = Palette.Get(PaletteColour.SurfaceRaised);
            panel = new ContentPanel(id, new PanelLook(fill, Padding, Tokens.ControlRounding, ContentGap, false, false), false);
            if (!panel.Success)
                return;

            if (DrawHeading(title, isOpen))
                storage.SetBool(openKey, !isOpen);
        }

        public readonly bool Success => panel.Success && isOpen;

        public void Dispose() => panel.Dispose();
    }

    private static bool DrawHeading(string title, bool isOpen)
    {
        var width = MathF.Max(ImGui.GetContentRegionAvail().X, 1f);
        var textOffset = Scaled.Px(ArrowBox + ArrowGap);
        var textWidth = MathF.Max(width - textOffset, 1f);
        var textHeight = ImGui.CalcTextSize(title, false, textWidth).Y;
        var clicked = ImGui.InvisibleButton("##heading", new Vector2(width, textHeight));

        var min = ImGui.GetItemRectMin();
        var colour = Interaction.Shade(Palette.Get(PaletteColour.AccentLavender));
        var arrow = isOpen ? FontAwesomeIcon.ChevronDown : FontAwesomeIcon.ChevronRight;
        var arrowCentre = min + new Vector2(Scaled.Px(ArrowBox * 0.5f), ImGui.GetTextLineHeight() * 0.5f);
        Paint.Icon(arrowCentre, IconSize.Small, arrow, colour);
        Paint.WrappedText(new Vector2(min.X + textOffset, min.Y), colour, title, textWidth);
        return clicked;
    }
}
