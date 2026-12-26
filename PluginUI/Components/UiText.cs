using System;
using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Utility.Raii;
using PluginUI.Drawing;
using PluginUI.Fonts;
using PluginUI.Theme;

namespace PluginUI.Components;

public static class UiText
{
    public static void Draw(string text, Tone tone = Tone.Secondary, TextSize size = TextSize.Body)
    {
        using var font = UiFonts.Push(size);
        using var colour = ImRaii.PushColor(ImGuiCol.Text, ColourFor(tone));
        using var wrap = ImRaii.TextWrapPos(0f);
        ImGui.TextUnformatted(text);
    }

    public static void DrawFitted(string text, Tone tone = Tone.Secondary, TextSize size = TextSize.Body) =>
        DrawFittedColour(text, ColourFor(tone), size);

    public static void DrawLane(int lane, string text, TextSize size = TextSize.Body)
    {
        var colour = Interaction.IsDisabled ? Palette.Get(PaletteColour.TextDisabled) : Palette.Lane(lane);
        DrawFittedColour(text, colour, size);
    }

    private static void DrawFittedColour(string text, Vector4 colour, TextSize size)
    {
        bool isShortened;

        using (UiFonts.Push(size))
        {
            var textSize = ImGui.CalcTextSize(text);
            var available = MathF.Max(ImGui.GetContentRegionAvail().X, 1f);
            var width = MathF.Min(textSize.X, available);
            isShortened = !Paint.Fits(text, available);

            ImGui.Dummy(new Vector2(width, ImGui.GetTextLineHeight()));
            Paint.FittedText(ImGui.GetItemRectMin(), colour, text, available);
        }

        if (isShortened)
            UiTooltip.ForLastItem(text);
    }

    private static Vector4 ColourFor(Tone tone) =>
        Interaction.IsDisabled ? Palette.Get(PaletteColour.TextDisabled) : ToneColours.For(tone);
}
