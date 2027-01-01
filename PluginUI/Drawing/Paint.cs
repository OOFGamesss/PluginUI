using System;
using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface;
using Dalamud.Interface.Textures;
using Dalamud.Interface.Textures.TextureWraps;
using PluginUI.Fonts;
using PluginUI.Theme;

namespace PluginUI.Drawing;

internal static class Paint
{
    private const string Ellipsis = "...";
    private const float RoundingAllowance = 1f;
    private const char TallestDigit = '0';

    internal static void Fill(Vector2 min, Vector2 max, Vector4 colour, float rounding)
    {
        var drawList = ImGui.GetWindowDrawList();
        drawList.AddRectFilled(min, max, ImGui.GetColorU32(colour), Scaled.Px(rounding));
    }

    internal static void Outline(Vector2 min, Vector2 max, Vector4 colour, float rounding)
    {
        var drawList = ImGui.GetWindowDrawList();
        var thickness = Scaled.Px(Tokens.BorderSize);
        drawList.AddRect(min, max, ImGui.GetColorU32(colour), Scaled.Px(rounding), ImDrawFlags.None, thickness);
    }

    internal static void Dot(Vector2 centre, float diameter, Vector4 colour)
    {
        var drawList = ImGui.GetWindowDrawList();
        var radius = Scaled.Px(diameter) * 0.5f;
        drawList.AddCircleFilled(centre, radius, ImGui.GetColorU32(colour));
    }

    internal static void Text(Vector2 position, Vector4 colour, ImU8String text)
    {
        var drawList = ImGui.GetWindowDrawList();
        drawList.AddText(position, ImGui.GetColorU32(colour), text);
    }

    internal static void CentredText(Vector2 centre, Vector4 colour, string text)
    {
        var position = centre - (ImGui.CalcTextSize(text) * 0.5f);
        Text(position, colour, text);
    }

    internal static void CentredNumber(Vector2 centre, Vector4 colour, int number)
    {
        var text = number.ToString();
        var digit = FindGlyph(TallestDigit);
        var scale = ImGui.GetFontSize() / ImGui.GetFont().FontSize;
        var digitMiddle = (digit.Y0 + digit.Y1) * 0.5f * scale;

        var left = centre.X - (ImGui.CalcTextSize(text).X * 0.5f);
        var top = centre.Y - digitMiddle;
        var position = new Vector2(NearestPixel(left), NearestPixel(top));
        Text(position, colour, text);
    }

    internal static void WrappedText(Vector2 position, Vector4 colour, string text, float width)
    {
        var drawList = ImGui.GetWindowDrawList();
        drawList.AddText(ImGui.GetFont(), ImGui.GetFontSize(), position, ImGui.GetColorU32(colour), text, width);
    }

    internal static bool Fits(string text, float width) => ImGui.CalcTextSize(text).X <= width + RoundingAllowance;

    internal static void FittedText(Vector2 position, Vector4 colour, string text, float width) =>
        FittedText(ImGui.GetWindowDrawList(), position, colour, text, width);

    internal static void FittedText(ImDrawListPtr drawList, Vector2 position, Vector4 colour, string text, float width)
    {
        var packedColour = ImGui.GetColorU32(colour);
        if (Fits(text, width))
        {
            drawList.AddText(position, packedColour, text);
            return;
        }

        var ellipsisWidth = ImGui.CalcTextSize(Ellipsis).X;
        var length = FittingLength(text, width - ellipsisWidth);
        var visible = text.AsSpan(0, length);
        var ellipsisPosition = new Vector2(position.X + ImGui.CalcTextSize(visible).X, position.Y);

        drawList.AddText(position, packedColour, visible);
        drawList.AddText(ellipsisPosition, packedColour, Ellipsis);
    }

    internal static void Image(Vector2 min, Vector2 max, ISharedImmediateTexture texture)
    {
        var wrap = texture.GetWrapOrDefault();
        if (wrap == null)
            return;

        Image(min, max, wrap);
    }

    internal static void Image(Vector2 min, Vector2 max, IDalamudTextureWrap image)
    {
        var drawList = ImGui.GetWindowDrawList();
        var tint = ImGui.GetColorU32(Vector4.One);
        drawList.AddImage(image.Handle, min, max, Vector2.Zero, Vector2.One, tint);
    }

    internal static void CircleImage(Vector2 min, Vector2 max, IDalamudTextureWrap image)
    {
        var drawList = ImGui.GetWindowDrawList();
        var tint = ImGui.GetColorU32(Vector4.One);
        var inset = SquareInset(image.Size);
        var radius = (max.X - min.X) * 0.5f;
        drawList.AddImageRounded(image.Handle, min, max, inset, Vector2.One - inset, tint, radius);
    }

    internal static void Icon(Vector2 centre, IconSize size, FontAwesomeIcon icon, Vector4 colour) =>
        Icon(ImGui.GetWindowDrawList(), centre, size, icon, colour);

    internal static void Icon(ImDrawListPtr drawList, Vector2 centre, IconSize size, FontAwesomeIcon icon, Vector4 colour)
    {
        if (icon == FontAwesomeIcon.None)
            return;

        if (!UiFonts.TryPushIcon(size, out var font))
            return;

        using (font)
        {
            var glyph = UiFonts.Glyph(icon);
            var position = centre - (ImGui.CalcTextSize(glyph) * 0.5f);
            drawList.AddText(position, ImGui.GetColorU32(colour), glyph);
        }
    }

    private static float NearestPixel(float value) => MathF.Floor(value + 0.5f);

    private static unsafe ImFontGlyph FindGlyph(char character)
    {
        ImFontGlyph* glyph = ImGui.GetFont().FindGlyph(character);
        return glyph == null ? default : *glyph;
    }

    private static Vector2 SquareInset(Vector2 imageSize)
    {
        var shortestSide = MathF.Min(imageSize.X, imageSize.Y);
        if (shortestSide <= 0f)
            return Vector2.Zero;

        var visible = new Vector2(shortestSide) / imageSize;
        return (Vector2.One - visible) * 0.5f;
    }

    private static int FittingLength(string text, float width)
    {
        var shortest = 0;
        var longest = text.Length;

        while (shortest < longest)
        {
            var length = (shortest + longest + 1) / 2;
            var candidateWidth = ImGui.CalcTextSize(text.AsSpan(0, length)).X;
            if (candidateWidth <= width)
                shortest = length;
            else
                longest = length - 1;
        }

        return shortest;
    }
}
