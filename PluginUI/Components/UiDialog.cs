using System;
using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Utility.Raii;
using PluginUI.Drawing;
using PluginUI.Fonts;
using PluginUI.Theme;

namespace PluginUI.Components;

public static class UiDialog
{
    private const float OuterMargin = 16f;
    private const float OptionHeight = 48f;
    private const float OptionPadding = 18f;

    private static readonly Vector2 Centre = new(0.5f);

    public static void Open(string id) => ImGui.OpenPopup(id);

    public static Scope Begin(string id, string title = "", string description = "", string closeLabel = "Cancel") =>
        new(id, title, description, closeLabel);

    public ref struct Scope : IDisposable
    {
        private readonly string closeLabel;
        private ImRaii.PopupDisposable popup;

        internal Scope(string id, string title, string description, string closeLabel)
        {
            this.closeLabel = closeLabel;
            var owner = ImGuiP.GetCurrentWindow().RootWindow;
            var ownerMin = owner.Pos;
            var ownerSize = owner.Size;
            var ownerRounding = owner.WindowRounding;

            popup = BeginPopup(id, ownerMin, ownerSize);
            if (!popup.Success)
                return;

            PaintBackground(ownerMin, ownerMin + ownerSize, ownerRounding);
            if (title.Length > 0)
                UiText.Draw(title, Tone.Primary, TextSize.Heading);

            if (description.Length > 0)
                UiText.Draw(description, Tone.Muted);
        }

        public readonly bool Success => popup.Success;

        public readonly bool Option(string id, string label, string detail = "")
        {
            var clicked = DrawOption(id, label, detail, PaletteColour.BorderSubtle, PaletteColour.TextPrimary);
            if (clicked)
                ImGui.CloseCurrentPopup();

            return clicked;
        }

        public void Dispose()
        {
            if (popup.Success)
                DrawClose(closeLabel);

            popup.Dispose();
        }
    }

    private static ImRaii.PopupDisposable BeginPopup(string id, Vector2 ownerMin, Vector2 ownerSize)
    {
        var width = MathF.Min(Scaled.Px(Tokens.DialogWidth), ownerSize.X - Scaled.Px(OuterMargin * 2f));
        ImGui.SetNextWindowPos(ownerMin + (ownerSize * 0.5f), ImGuiCond.Always, Centre);
        ImGui.SetNextWindowSizeConstraints(new Vector2(width, 0f), new Vector2(width, float.MaxValue));

        using var colour = ImRaii.PushColor(ImGuiCol.PopupBg, Vector4.Zero);
        using var sizes = ImRaii.PushStyle(ImGuiStyleVar.WindowPadding, Scaled.Px(Tokens.DialogPadding))
            .Push(ImGuiStyleVar.PopupBorderSize, 0f);
        return ImRaii.Popup(id);
    }

    private static void PaintBackground(Vector2 ownerMin, Vector2 ownerMax, float ownerRounding)
    {
        var drawList = ImGui.GetWindowDrawList();
        var dim = Interaction.WithOpacity(Palette.Get(PaletteColour.SurfaceCanvas), Tokens.DimOpacity);
        using (ImRaii.PushClipRect(ownerMin, ownerMax, false))
            drawList.AddRectFilled(ownerMin, ownerMax, ImGui.GetColorU32(dim), ownerRounding);

        var min = ImGui.GetWindowPos();
        var max = min + ImGui.GetWindowSize();
        using (ImRaii.PushClipRect(min, max, false))
        {
            Paint.Fill(min, max, Palette.Get(PaletteColour.SurfaceCard), Tokens.FeatureRounding);
            Paint.Outline(min, max, Palette.Get(PaletteColour.BorderDefault), Tokens.FeatureRounding);
        }
    }

    private static void DrawClose(string label)
    {
        UiDivider.Draw();
        if (DrawOption("##cancel", label, "", PaletteColour.SurfaceCard, PaletteColour.TextSecondary))
            ImGui.CloseCurrentPopup();
    }

    private static bool DrawOption(string id, string label, string detail, PaletteColour fill, PaletteColour text)
    {
        using var idScope = ImRaii.PushId(id);

        var width = MathF.Max(ImGui.GetContentRegionAvail().X, 1f);
        var clicked = ImGui.InvisibleButton("##option", new Vector2(width, Scaled.HeightFor(OptionHeight)));
        var min = ImGui.GetItemRectMin();
        var max = ImGui.GetItemRectMax();
        var padding = Scaled.Px(OptionPadding);
        var textTop = (min.Y + max.Y - ImGui.GetTextLineHeight()) * 0.5f;
        var detailWidth = ImGui.CalcTextSize(detail).X;
        var labelWidth = width - (padding * 2f) - detailWidth - Scaled.Px(Tokens.ControlGap);

        Paint.Fill(min, max, Interaction.Shade(Palette.Get(fill)), Tokens.LargeControlRounding);
        Paint.Outline(min, max, Palette.Get(PaletteColour.BorderDefault), Tokens.LargeControlRounding);
        var labelColour = Interaction.IsDisabled ? PaletteColour.TextDisabled : text;
        Paint.FittedText(new Vector2(min.X + padding, textTop), Palette.Get(labelColour), label, labelWidth);
        Paint.Text(new Vector2(max.X - padding - detailWidth, textTop), Palette.Get(PaletteColour.TextMuted), detail);
        return clicked;
    }
}
