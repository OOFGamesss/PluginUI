using System;
using System.Globalization;
using System.Numerics;

namespace PluginUI.Theme;

internal static class HexColour
{
    private const int TextLength = 9;

    internal static string Format(Vector4 colour)
    {
        var red = ToByte(colour.X);
        var green = ToByte(colour.Y);
        var blue = ToByte(colour.Z);
        var alpha = ToByte(colour.W);
        return $"#{red:X2}{green:X2}{blue:X2}{alpha:X2}";
    }

    internal static Vector4 Parse(string text)
    {
        if (!TryParse(text, out var colour))
            throw new FormatException($"'{text}' is not a colour in the form #RRGGBBAA.");

        return colour;
    }

    internal static bool TryParse(string text, out Vector4 colour)
    {
        colour = Vector4.Zero;

        if (text.Length != TextLength || text[0] != '#')
            return false;

        var redIsValid = TryReadChannel(text, 1, out var red);
        var greenIsValid = TryReadChannel(text, 3, out var green);
        var blueIsValid = TryReadChannel(text, 5, out var blue);
        var alphaIsValid = TryReadChannel(text, 7, out var alpha);
        if (!redIsValid || !greenIsValid || !blueIsValid || !alphaIsValid)
            return false;

        colour = new Vector4(red, green, blue, alpha);
        return true;
    }

    internal static int ToByte(float channel)
    {
        var clamped = Math.Clamp(channel, 0f, 1f);
        return (int)MathF.Round(clamped * byte.MaxValue);
    }

    private static bool TryReadChannel(string text, int start, out float channel)
    {
        var digits = text.AsSpan(start, 2);
        var isValid = byte.TryParse(digits, NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out var value);
        channel = value / (float)byte.MaxValue;
        return isValid;
    }
}
