using System;
using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface;
using Dalamud.Interface.Textures;
using Dalamud.Interface.Utility.Raii;
using PluginUI.Drawing;
using PluginUI.Fonts;
using PluginUI.Layout;
using PluginUI.Theme;

namespace PluginUI.Components;

public static class UiButton
{
    private const float NormalPadding = 12f;
    private const float LargePadding = 24f;
    private const float PictureGap = 8f;

    public static bool Draw(
        string id,
        FontAwesomeIcon icon,
        string label,
        Variant variant = Variant.Primary,
        ButtonSize size = ButtonSize.Normal,
        bool fill = false,
        string tooltip = "",
        float minimumWidth = 0f)
    {
        var content = new ButtonContent(icon, null, label);
        return DrawContent(id, content, variant, size, fill, tooltip, minimumWidth);
    }

    public static bool Draw(
        string id,
        ISharedImmediateTexture image,
        string label,
        Variant variant = Variant.Primary,
        ButtonSize size = ButtonSize.Normal,
        bool fill = false,
        string tooltip = "",
        float minimumWidth = 0f)
    {
        var content = new ButtonContent(FontAwesomeIcon.None, image, label);
        return DrawContent(id, content, variant, size, fill, tooltip, minimumWidth);
    }

    public static float MeasureWidth(FontAwesomeIcon icon, string label, ButtonSize size)
    {
        var pixels = MeasureScaledWidth(icon, label, size);
        return Scaled.Unscaled(pixels);
    }

    internal static float MeasureScaledWidth(FontAwesomeIcon icon, string label, ButtonSize size)
    {
        var content = new ButtonContent(icon, null, label);
        var padding = size == ButtonSize.Large ? LargePadding : NormalPadding;
        return MeasureContent(content) + Scaled.Px(padding * 2f);
    }

    internal static bool HasOutline(Variant variant) =>
        variant == Variant.Secondary || (variant == Variant.Positive && TableState.IsInRow);

    private static bool DrawContent(string id, ButtonContent content, Variant variant, ButtonSize size, bool fill, string tooltip, float minimumWidth)
    {
        using var idScope = ImRaii.PushId(id);

        var isLarge = size == ButtonSize.Large;
        var padding = Scaled.Px(isLarge ? LargePadding : NormalPadding);
        var contentWidth = MeasureContent(content);
        var naturalWidth = MathF.Max(contentWidth + (padding * 2f), Scaled.Px(minimumWidth));
        var width = ChooseWidth(naturalWidth, fill);
        var height = Scaled.HeightFor(isLarge ? Tokens.LargeControlHeight : Tokens.ControlHeight);

        var clicked = ImGui.InvisibleButton("##button", new Vector2(width, height));
        var min = ImGui.GetItemRectMin();
        var max = ImGui.GetItemRectMax();
        var colours = PaintBackground(min, max, variant, isLarge);

        var contentLeft = min.X + padding;
        if (isLarge)
            contentLeft = MathF.Max(contentLeft, (min.X + max.X - contentWidth) * 0.5f);

        PaintContent(content, contentLeft, max.X - padding, (min.Y + max.Y) * 0.5f, colours.Label);
        UiTooltip.ForLastItem(tooltip);
        return clicked;
    }

    private static float ChooseWidth(float naturalWidth, bool fill)
    {
        if (ColumnState.Current.FitsContent)
            return naturalWidth;

        var available = MathF.Max(ImGui.GetContentRegionAvail().X, 1f);
        return fill ? available : MathF.Min(naturalWidth, available);
    }

    private static VariantColours PaintBackground(Vector2 min, Vector2 max, Variant variant, bool isLarge)
    {
        var rounding = isLarge ? Tokens.LargeControlRounding : Tokens.ControlRounding;

        if (Interaction.IsDisabled)
        {
            var disabled = VariantColours.Disabled();
            Paint.Fill(min, max, disabled.Fill, rounding);
            return disabled;
        }

        var colours = VariantColours.For(variant);
        Paint.Fill(min, max, Interaction.Shade(colours.Fill), rounding);
        if (HasOutline(variant))
            Paint.Outline(min, max, Palette.Get(PaletteColour.BorderDefault), rounding);

        return colours;
    }

    private static float MeasureContent(ButtonContent content)
    {
        var labelWidth = ImGui.CalcTextSize(content.Label).X;
        return content.HasPicture ? PictureWidth(content) + Scaled.Px(PictureGap) + labelWidth : labelWidth;
    }

    private static float PictureWidth(ButtonContent content)
    {
        var width = content.Image != null ? Tokens.ButtonImage : Tokens.SmallIcon;
        return Scaled.Px(width);
    }

    private static void PaintContent(ButtonContent content, float left, float right, float centreY, Vector4 colour)
    {
        var labelLeft = left;

        if (content.HasPicture)
        {
            var width = PictureWidth(content);
            PaintPicture(content, new Vector2(left + (width * 0.5f), centreY), colour);
            labelLeft += width + Scaled.Px(PictureGap);
        }

        var labelTop = centreY - (ImGui.GetTextLineHeight() * 0.5f);
        Paint.FittedText(new Vector2(labelLeft, labelTop), colour, content.Label, right - labelLeft);
    }

    private static void PaintPicture(ButtonContent content, Vector2 centre, Vector4 colour)
    {
        if (content.Image == null)
        {
            Paint.Icon(centre, IconSize.Small, content.Icon, colour);
            return;
        }

        var halfSize = new Vector2(Scaled.Px(Tokens.ButtonImage) * 0.5f);
        Paint.Image(centre - halfSize, centre + halfSize, content.Image);
    }
}
