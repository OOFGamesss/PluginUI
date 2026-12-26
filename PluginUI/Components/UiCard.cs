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

public static class UiCard
{
    private const float SubtitleGap = 5f;
    private const float DetailGap = 10f;

    public static Scope Begin(
        string id,
        CardStyle style,
        string title = "",
        string subtitle = "",
        string detail = "",
        bool stretch = false,
        bool accent = false) => new(id, style, title, subtitle, detail, stretch, accent);

    public ref struct Scope : IDisposable
    {
        private readonly Vector2 headerMin;
        private readonly float titleRight;
        private readonly bool hasDivider;
        private ContentPanel panel;

        internal Scope(string id, CardStyle style, string title, string subtitle, string detail, bool stretch, bool accent)
        {
            panel = new ContentPanel(id, LookFor(style, accent), stretch);
            if (!panel.Success)
                return;

            headerMin = ImGui.GetCursorScreenPos();
            titleRight = DrawHeader(style, title, subtitle, detail);
            hasDivider = style == CardStyle.Panel && title.Length > 0;
        }

        public readonly bool Success => panel.Success;

        public readonly bool HeaderAction(
            string id,
            FontAwesomeIcon icon,
            string label,
            Variant variant,
            ButtonSize size = ButtonSize.Normal,
            string tooltip = "",
            float minimumWidth = 0f)
        {
            var naturalWidth = UiButton.MeasureScaledWidth(icon, label, size);
            var width = MathF.Max(naturalWidth, Scaled.Px(minimumWidth));
            var right = headerMin.X + ImGui.GetContentRegionAvail().X;
            var left = right - width;
            if (left < titleRight + Scaled.Px(DetailGap))
                return UiButton.Draw(id, icon, label, variant, size, false, tooltip, minimumWidth);

            var cursor = ImGui.GetCursorScreenPos();
            var top = hasDivider ? CentreOnTitle(headerMin.Y, size) : headerMin.Y;
            ImGui.SetCursorScreenPos(new Vector2(left, top));
            var clicked = UiButton.Draw(id, icon, label, variant, size, false, tooltip, minimumWidth);

            var bottom = MathF.Max(cursor.Y, ImGui.GetCursorScreenPos().Y);
            ImGui.SetCursorScreenPos(new Vector2(cursor.X, bottom));
            return clicked;
        }

        public readonly CardFooter BeginFooter() => new("##footer");

        public void Dispose() => panel.Dispose();
    }

    private static float CentreOnTitle(float titleTop, ButtonSize size)
    {
        var designHeight = size == ButtonSize.Large ? Tokens.LargeControlHeight : Tokens.ControlHeight;
        var buttonHeight = Scaled.HeightFor(designHeight);

        using var font = UiFonts.Push(TextSize.Heading);
        var titleHeight = ImGui.GetTextLineHeight();
        return MathF.Floor(titleTop + ((titleHeight - buttonHeight) * 0.5f));
    }

    private static PanelLook LookFor(CardStyle style, bool accent)
    {
        var fill = Palette.Get(PaletteColour.SurfaceCard);
        return style switch
        {
            CardStyle.Feature => new PanelLook(fill, Tokens.FeaturePadding, Tokens.FeatureRounding, Tokens.ControlGap, true, accent),
            CardStyle.Compact => new PanelLook(fill, Tokens.CompactPadding, Tokens.PanelRounding, Tokens.ControlGap, true, accent),
            _ => new PanelLook(fill, Tokens.PanelPadding, Tokens.PanelRounding, Tokens.ControlGap, true, accent),
        };
    }

    private static float DrawHeader(CardStyle style, string title, string subtitle, string detail)
    {
        var right = ImGui.GetCursorScreenPos().X;
        if (title.Length == 0)
            return right;

        if (style == CardStyle.Panel)
        {
            right = DrawTitleLine(title, detail, Tone.Accent, TextSize.Heading, false, true);
            UiDivider.Draw();
            if (subtitle.Length > 0)
                UiText.Draw(subtitle, Tone.Muted);

            return right;
        }

        var isFeature = style == CardStyle.Feature;
        var titleTone = isFeature ? Tone.Primary : Tone.Accent;
        var titleSize = isFeature ? TextSize.Heading : TextSize.Body;
        var gap = subtitle.Length > 0 ? SubtitleGap : Tokens.ControlGap;
        using (ImRaii.PushStyle(ImGuiStyleVar.ItemSpacing, Scaled.Px(new Vector2(Tokens.ControlGap, gap))))
            right = DrawTitleLine(title, detail, titleTone, titleSize, isFeature, false);

        if (subtitle.Length > 0)
        {
            UiText.Draw(subtitle, Tone.Muted, TextSize.Small);
            right = MathF.Max(right, ImGui.GetItemRectMax().X);
        }

        return right;
    }

    private static float DrawTitleLine(string title, string detail, Tone tone, TextSize size, bool detailIsPill, bool detailAtRight)
    {
        var min = ImGui.GetCursorScreenPos();
        var available = MathF.Max(ImGui.GetContentRegionAvail().X, 1f);
        var hasDetail = detail.Length > 0;
        var detailSize = hasDetail ? MeasureDetail(detail, detailIsPill) : Vector2.Zero;
        var reserved = hasDetail ? detailSize.X + Scaled.Px(DetailGap) : 0f;
        var colour = ToneColours.For(tone);
        float titleWidth;
        float lineHeight;

        using (UiFonts.Push(size))
        {
            var titleSpace = available - reserved;
            titleWidth = MathF.Min(ImGui.CalcTextSize(title).X, titleSpace);
            lineHeight = MathF.Max(ImGui.GetTextLineHeight(), detailSize.Y);
            var titleTop = min.Y + ((lineHeight - ImGui.GetTextLineHeight()) * 0.5f);
            Paint.FittedText(new Vector2(min.X, titleTop), colour, title, titleSpace);
        }

        ImGui.Dummy(new Vector2(available, lineHeight));
        if (!hasDetail)
            return min.X + titleWidth;

        var detailLeft = min.X + titleWidth + Scaled.Px(DetailGap);
        if (detailAtRight)
            detailLeft = min.X + available - detailSize.X;

        var detailMin = new Vector2(detailLeft, min.Y + ((lineHeight - detailSize.Y) * 0.5f));
        PaintDetail(detailMin, detailSize, detail, detailIsPill);
        return detailMin.X + detailSize.X;
    }

    private static Vector2 MeasureDetail(string detail, bool isPill)
    {
        if (isPill)
            return UiBadge.MeasureCount(detail);

        using var font = UiFonts.Push(TextSize.Small);
        return ImGui.CalcTextSize(detail);
    }

    private static void PaintDetail(Vector2 min, Vector2 size, string detail, bool isPill)
    {
        if (isPill)
        {
            UiBadge.PaintCount(min, size, detail);
            return;
        }

        using var font = UiFonts.Push(TextSize.Small);
        Paint.Text(min, Palette.Get(PaletteColour.TextMuted), detail);
    }
}
