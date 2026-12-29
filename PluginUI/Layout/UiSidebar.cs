using System;
using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface;
using Dalamud.Interface.Textures;
using Dalamud.Interface.Utility.Raii;
using PluginUI.Components;
using PluginUI.Drawing;
using PluginUI.Fonts;
using PluginUI.Theme;

namespace PluginUI.Layout;

public static class UiSidebar
{
    private const float LeftMargin = 15f;
    private const float RightMargin = 13f;
    private const float BrandIndent = 2f;
    private const float BrandTop = 29f;
    private const float BrandImage = 36f;
    private const float BrandGap = 9f;
    private const float DividerTop = 88f;
    private const float RowsTop = 101f;
    private const float FooterHeight = 87f;
    private const float FooterGap = 12f;
    private const float NoteCentre = 25f;
    private const float NoteIndent = 3f;
    private const float NoteImage = 28f;

    private const float RowHeight = 40f;
    private const float RowSpacing = 6f;
    private const float RowRounding = 6f;
    private const float RowIconCentre = 23f;
    private const float RowLabelLeft = 43f;
    private const float ChevronGap = 10f;
    private const float ChevronBox = 18f;
    private const float BadgeGap = 8f;

    private const float SubRowHeight = 28f;
    private const float SubRowSpacing = 3f;
    private const float SubRowRounding = 5f;
    private const float SubRowIconCentre = 29f;
    private const float SubRowLabelLeft = 46f;

    public static Scope Begin(string id, ISharedImmediateTexture image, string title, string note = "", ISharedImmediateTexture? noteImage = null) =>
        new(id, image, title, note, noteImage);

    public static bool Row(string id, FontAwesomeIcon icon, string label, bool selected, string badge = "", Tone badgeTone = Tone.Accent) =>
        DrawRow(id, icon, label, selected, FontAwesomeIcon.None, badge, badgeTone);

    public static bool Group(string id, FontAwesomeIcon icon, string label, bool selected, bool expanded)
    {
        var chevron = expanded ? FontAwesomeIcon.ChevronDown : FontAwesomeIcon.ChevronRight;
        return DrawRow(id, icon, label, selected, chevron, "", Tone.Accent);
    }

    public static bool SubRow(string id, FontAwesomeIcon icon, string label, bool selected)
    {
        using var idScope = ImRaii.PushId(id);
        using var font = UiFonts.Push(TextSize.Small);

        var clicked = PlaceRow("##subRow", SubRowHeight, SubRowSpacing);
        var background = selected ? PaletteColour.SurfaceRaised : PaletteColour.SurfaceSidebar;

        PaintBackground(Palette.Get(background), selected, SubRowRounding);
        PaintIcon(icon, IconSize.Medium, selected, SubRowIconCentre);
        PaintLabel(label, selected, SubRowLabelLeft, 0f);
        return clicked;
    }

    private static bool DrawRow(string id, FontAwesomeIcon icon, string label, bool selected, FontAwesomeIcon chevron, string badge, Tone badgeTone)
    {
        using var idScope = ImRaii.PushId(id);

        var clicked = PlaceRow("##row", RowHeight, RowSpacing);
        var background = Palette.Get(PaletteColour.SurfaceSidebar);
        if (selected)
            background = Vector4.Lerp(background, Palette.Get(PaletteColour.SurfaceSelected), Tokens.SelectedOpacity);

        PaintBackground(background, selected, RowRounding);
        PaintIcon(icon, IconSize.Large, selected, RowIconCentre);

        if (badge.Length > 0)
        {
            var badgeWidth = PaintBadge(badge, badgeTone);
            PaintLabel(label, selected, RowLabelLeft, Scaled.Unscaled(badgeWidth) + BadgeGap + RowSpacing);
            return clicked;
        }

        if (chevron == FontAwesomeIcon.None)
        {
            PaintLabel(label, selected, RowLabelLeft, 0f);
            return clicked;
        }

        PaintLabel(label, selected, RowLabelLeft, ChevronGap + ChevronBox);
        PaintChevron(chevron, label, selected);
        return clicked;
    }

    private static bool PlaceRow(string name, float height, float spacing)
    {
        var width = MathF.Max(ImGui.GetContentRegionAvail().X, 1f);
        var size = new Vector2(width, Scaled.HeightFor(height));

        using var itemSpacing = ImRaii.PushStyle(ImGuiStyleVar.ItemSpacing, Scaled.Px(new Vector2(0f, spacing)));
        return ImGui.InvisibleButton(name, size);
    }

    private static void PaintBackground(Vector4 background, bool selected, float rounding)
    {
        var isTouched = ImGui.IsItemHovered() || ImGui.IsItemActive();
        if (!selected && !isTouched)
            return;

        Paint.Fill(ImGui.GetItemRectMin(), ImGui.GetItemRectMax(), Interaction.Shade(background), rounding);
    }

    private static void PaintIcon(FontAwesomeIcon icon, IconSize size, bool selected, float centre)
    {
        var position = new Vector2(ImGui.GetItemRectMin().X + Scaled.Px(centre), RowCentreY());
        Paint.Icon(position, size, icon, RowColour(selected));
    }

    private static void PaintLabel(string label, bool selected, float left, float reservedRight)
    {
        var x = ImGui.GetItemRectMin().X + Scaled.Px(left);
        var y = RowCentreY() - (ImGui.GetTextLineHeight() * 0.5f);
        var width = ImGui.GetItemRectMax().X - x - Scaled.Px(reservedRight);
        Paint.FittedText(new Vector2(x, y), RowColour(selected), label, width);
    }

    private static void PaintChevron(FontAwesomeIcon chevron, string label, bool selected)
    {
        var halfBox = Scaled.Px(ChevronBox * 0.5f);
        var labelRight = ImGui.GetItemRectMin().X + Scaled.Px(RowLabelLeft) + ImGui.CalcTextSize(label).X;
        var besideLabel = labelRight + Scaled.Px(ChevronGap) + halfBox;
        var furthestRight = ImGui.GetItemRectMax().X - halfBox;
        var centre = new Vector2(MathF.Min(besideLabel, furthestRight), RowCentreY());
        Paint.Icon(centre, IconSize.Medium, chevron, RowColour(selected));
    }

    private static float PaintBadge(string badge, Tone tone)
    {
        var size = UiBadge.MeasureStatus(badge);
        var right = ImGui.GetItemRectMax().X - Scaled.Px(RowSpacing);
        var min = new Vector2(right - size.X, RowCentreY() - (size.Y * 0.5f));
        UiBadge.PaintStatus(min, size, badge, tone);
        return size.X;
    }

    private static float RowCentreY() => (ImGui.GetItemRectMin().Y + ImGui.GetItemRectMax().Y) * 0.5f;

    private static Vector4 RowColour(bool selected)
    {
        if (Interaction.IsDisabled)
            return Palette.Get(PaletteColour.TextDisabled);

        var name = selected ? PaletteColour.AccentLavender : PaletteColour.TextSecondary;
        return Palette.Get(name);
    }

    public ref struct Scope : IDisposable
    {
        private const ImGuiWindowFlags ChildFlags = ImGuiWindowFlags.NoScrollbar | ImGuiWindowFlags.NoScrollWithMouse;

        private readonly Vector2 min;
        private readonly Vector2 max;
        private ImRaii.ChildDisposable child;

        internal Scope(string id, ISharedImmediateTexture image, string title, string note, ISharedImmediateTexture? noteImage)
        {
            min = ImGui.GetCursorScreenPos();
            max = new Vector2(min.X + Scaled.Px(Tokens.SidebarWidth), WindowArea.Max.Y);

            PaintSurface(min, max);
            child = ImRaii.Child(id, Vector2.Max(max - min, Vector2.One), false, ChildFlags);
            if (!child.Success)
                return;

            DrawEdge();
            DrawBrand(image, title);
            DrawNote(note, noteImage);
        }

        public readonly bool Success => child.Success;

        private readonly float ContentRight => max.X - Scaled.Px(RightMargin);

        public readonly ImRaii.ChildDisposable BeginRows()
        {
            var rowsMin = min + Scaled.Px(new Vector2(LeftMargin, RowsTop));
            var rowsMax = new Vector2(ContentRight, max.Y - Scaled.Px(FooterHeight + FooterGap));
            ImGui.SetCursorScreenPos(rowsMin);
            return ImRaii.Child("##rows", Vector2.Max(rowsMax - rowsMin, Vector2.One));
        }

        public readonly ImRaii.ChildDisposable BeginFooter()
        {
            var footerMin = new Vector2(min.X + Scaled.Px(LeftMargin), max.Y - Scaled.Px(FooterHeight));
            var footerSize = new Vector2(ContentRight - footerMin.X, Scaled.HeightFor(RowHeight));
            ImGui.SetCursorScreenPos(footerMin);
            return ImRaii.Child("##footer", footerSize, false, ChildFlags);
        }

        public void Dispose()
        {
            child.Dispose();
            ImGui.SetCursorScreenPos(new Vector2(max.X, min.Y));
        }

        private static void PaintSurface(Vector2 min, Vector2 max)
        {
            var drawList = ImGui.GetWindowDrawList();
            var colour = ImGui.GetColorU32(Palette.Get(PaletteColour.SurfaceSidebar));
            drawList.AddRectFilled(min, max, colour, WindowArea.Rounding, ImDrawFlags.RoundCornersBottomLeft);
        }

        private readonly void DrawEdge()
        {
            var edgeMin = new Vector2(max.X - Scaled.Px(Tokens.BorderSize), min.Y);
            Paint.Fill(edgeMin, max, Palette.Get(PaletteColour.BorderSubtle), 0f);
        }

        private readonly void DrawBrand(ISharedImmediateTexture image, string title)
        {
            var imageMin = min + Scaled.Px(new Vector2(LeftMargin + BrandIndent, BrandTop));
            var imageMax = imageMin + new Vector2(Scaled.Px(BrandImage));
            Paint.Image(imageMin, imageMax, image);

            using (UiFonts.Push(TextSize.Heading))
            {
                var titleX = imageMax.X + Scaled.Px(BrandGap);
                var titleY = ((imageMin.Y + imageMax.Y) * 0.5f) - (ImGui.GetTextLineHeight() * 0.5f);
                Paint.FittedText(new Vector2(titleX, titleY), Palette.Get(PaletteColour.TextPrimary), title, ContentRight - titleX);
            }

            var dividerMin = min + Scaled.Px(new Vector2(LeftMargin, DividerTop));
            var dividerMax = new Vector2(ContentRight, dividerMin.Y + Scaled.Px(Tokens.BorderSize));
            Paint.Fill(dividerMin, dividerMax, Palette.Get(PaletteColour.BorderDefault), 0f);
        }

        private readonly void DrawNote(string note, ISharedImmediateTexture? noteImage)
        {
            var centreY = max.Y - Scaled.Px(NoteCentre);
            var textLeft = LeftMargin + NoteIndent;
            if (noteImage != null)
            {
                DrawNoteImage(noteImage, centreY);
                textLeft = LeftMargin + RowLabelLeft;
            }

            using var font = UiFonts.Push(TextSize.Small);
            var x = min.X + Scaled.Px(textLeft);
            var y = centreY - (ImGui.GetTextLineHeight() * 0.5f);
            Paint.FittedText(new Vector2(x, y), Palette.Get(PaletteColour.TextDisabled), note, ContentRight - x);
        }

        private readonly void DrawNoteImage(ISharedImmediateTexture noteImage, float centreY)
        {
            var centre = new Vector2(min.X + Scaled.Px(LeftMargin + RowIconCentre), centreY);
            var halfSize = new Vector2(Scaled.Px(NoteImage) * 0.5f);
            Paint.Image(centre - halfSize, centre + halfSize, noteImage);
        }
    }
}
