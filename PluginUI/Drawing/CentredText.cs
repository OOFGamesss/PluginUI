using System;
using System.Numerics;
using Dalamud.Bindings.ImGui;

namespace PluginUI.Drawing;

internal static class CentredText
{
    internal static void Draw(string text, Vector4 colour, float maximumWidth)
    {
        var drawList = ImGui.GetWindowDrawList();
        var packedColour = ImGui.GetColorU32(colour);
        var lineHeight = ImGui.GetTextLineHeight();
        var available = MathF.Max(ImGui.GetContentRegionAvail().X, 1f);
        var wrapWidth = MathF.Min(maximumWidth, available);
        var min = ImGui.GetCursorScreenPos();
        var remaining = text.AsSpan();
        var lineCount = 0;

        while (remaining.Length > 0)
        {
            var length = LineLength(remaining, wrapWidth);
            var line = remaining[..length];
            var left = min.X + ((available - ImGui.CalcTextSize(line).X) * 0.5f);
            drawList.AddText(new Vector2(left, min.Y + (lineHeight * lineCount)), packedColour, line);
            remaining = remaining[length..].TrimStart(' ');
            lineCount++;
        }

        ImGui.Dummy(new Vector2(available, lineHeight * Math.Max(lineCount, 1)));
    }

    private static int LineLength(ReadOnlySpan<char> text, float width)
    {
        var accepted = 0;

        for (var i = 1; i <= text.Length; i++)
        {
            var isWordEnd = i == text.Length || text[i] == ' ';
            if (!isWordEnd)
                continue;

            var isTooWide = ImGui.CalcTextSize(text[..i]).X > width;
            if (isTooWide && accepted > 0)
                return accepted;

            accepted = i;
            if (isTooWide)
                return accepted;
        }

        return accepted;
    }
}
