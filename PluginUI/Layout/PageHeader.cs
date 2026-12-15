using System;
using System.Numerics;
using Dalamud.Bindings.ImGui;
using PluginUI.Components;
using PluginUI.Drawing;
using PluginUI.Fonts;
using PluginUI.Theme;

namespace PluginUI.Layout;

internal static class PageHeader
{
    private const float HeaderHeight = 100f;
    private const float HeaderInset = 17f;
    private const float SubtitleGap = 7f;
    private const float BadgeGap = 16f;
    private const float StackedBadgeGap = 10f;

    internal static float Draw(Vector2 min, float right, float margin, string title, string subtitle, string badge, Tone badgeTone)
    {
        var inset = Scaled.Px(HeaderInset);
        var left = min.X + margin;
        var contentWidth = MathF.Max(right - margin - left, 1f);

        var titleSize = MeasureTitle(title);
        var subtitleSize = ImGui.CalcTextSize(subtitle);
        var textWidth = MathF.Max(titleSize.X, subtitleSize.X);
        var titlePosition = new Vector2(left, min.Y + inset);
        var subtitlePosition = new Vector2(left, titlePosition.Y + titleSize.Y + Scaled.Px(SubtitleGap));
        var textBottom = subtitlePosition.Y + subtitleSize.Y;

        var hasBadge = badge.Length > 0;
        var badgeSize = hasBadge ? UiBadge.MeasurePage(badge) : Vector2.Zero;
        var badgeFitsBeside = textWidth + Scaled.Px(BadgeGap) + badgeSize.X <= contentWidth;
        var badgeIsBelow = hasBadge && !badgeFitsBeside;

        var contentBottom = textBottom;
        if (badgeIsBelow)
            contentBottom += Scaled.Px(StackedBadgeGap) + badgeSize.Y;

        var designHeight = Scaled.Px(HeaderHeight);
        var height = MathF.Max(designHeight, contentBottom + inset - min.Y);
        var bottom = min.Y + height;

        Paint.Fill(min, new Vector2(right, bottom), Palette.Get(PaletteColour.SurfaceSidebar), 0f);

        DrawTitle(titlePosition, title, contentWidth);
        Paint.FittedText(subtitlePosition, Palette.Get(PaletteColour.TextMuted), subtitle, contentWidth);

        if (!hasBadge)
            return bottom;

        var badgeMin = new Vector2(right - margin - badgeSize.X, min.Y + ((height - badgeSize.Y) * 0.5f));
        if (badgeIsBelow)
            badgeMin = new Vector2(left, textBottom + Scaled.Px(StackedBadgeGap));

        UiBadge.PaintPage(badgeMin, badgeSize, badge, badgeTone);
        return bottom;
    }

    private static Vector2 MeasureTitle(string title)
    {
        using var font = UiFonts.Push(TextSize.Display);
        return ImGui.CalcTextSize(title);
    }

    private static void DrawTitle(Vector2 position, string title, float width)
    {
        using var font = UiFonts.Push(TextSize.Display);
        Paint.FittedText(position, Palette.Get(PaletteColour.TextPrimary), title, width);
    }
}
