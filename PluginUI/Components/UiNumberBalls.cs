using System;
using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Utility.Raii;
using PluginUI.Drawing;
using PluginUI.Fonts;
using PluginUI.Theme;

namespace PluginUI.Components;

public static class UiNumberBalls
{
    private const float NormalDiameter = 34f;
    private const float SmallDiameter = 26f;
    private const float BallGap = 6f;
    private const float DiscShare = 0.66f;
    private const float LargestTextShare = 0.62f;
    private const float RingThickness = 2f;
    private const string WidestNumber = "00";

    public static Scope Begin(string id, string label = "", BallSize size = BallSize.Normal) => new(id, label, size);

    public readonly ref struct Scope : IDisposable
    {
        private readonly ImRaii.IdDisposable idScope;
        private readonly TextSize textSize;
        private readonly float diameter;
        private readonly float right;
        private readonly Vector2 start;

        internal Scope(string id, string label, BallSize size)
        {
            idScope = ImRaii.PushId(id);
            FieldStyle.DrawLabel(label);
            textSize = size == BallSize.Small ? TextSize.Micro : TextSize.Body;
            diameter = MeasureDiameter(size, textSize);
            start = ImGui.GetCursorScreenPos();
            right = start.X + ImGui.GetContentRegionAvail().X;
        }

        public void Ball(int number, Tone tone = Tone.Strong, bool isMatched = false, string tooltip = "")
        {
            PlaceNext(diameter);
            var centre = Reserve(diameter);
            PaintBall(centre, number, tone);
            if (isMatched)
                PaintRing(centre, diameter);

            UiTooltip.ForLastItem(tooltip);
        }

        public void Empty(string tooltip = "")
        {
            PlaceNext(diameter);
            var centre = Reserve(diameter);
            PaintCircle(centre, FieldStyle.Fill(), Palette.Get(PaletteColour.BorderDefault));
            UiTooltip.ForLastItem(tooltip);
        }

        public void Plus()
        {
            using var font = UiFonts.Push(textSize);
            var width = ImGui.CalcTextSize("+").X;
            PlaceNext(width);
            ImGui.Dummy(new Vector2(width, diameter));
            var centre = (ImGui.GetItemRectMin() + ImGui.GetItemRectMax()) * 0.5f;
            Paint.CentredText(centre, Palette.Get(PaletteColour.TextMuted), "+");
        }

        public bool Pick(int number, bool isPicked, Tone tone = Tone.Strong, string tooltip = "")
        {
            PlaceNext(diameter);
            using var numberScope = ImRaii.PushId(number);
            var clicked = ImGui.InvisibleButton("##ball", new Vector2(diameter));
            var centre = (ImGui.GetItemRectMin() + ImGui.GetItemRectMax()) * 0.5f;

            if (isPicked)
                PaintBall(centre, number, tone);
            else
                PaintChoice(centre, number);

            UiTooltip.ForLastItem(tooltip);
            return clicked;
        }

        public void Dispose() => idScope.Dispose();

        private void PlaceNext(float width)
        {
            var isFirst = ImGui.GetCursorScreenPos() == start;
            if (isFirst)
                return;

            var gap = Scaled.Px(BallGap);
            var nextRight = ImGui.GetItemRectMax().X + gap + width;
            if (nextRight <= right)
            {
                ImGui.SameLine(0f, gap);
                return;
            }

            var spacing = ImGui.GetStyle().ItemSpacing.Y;
            ImGui.SetCursorPosY(ImGui.GetCursorPosY() - spacing + gap);
        }

        private void PaintBall(Vector2 centre, int number, Tone tone)
        {
            var isDisabled = Interaction.IsDisabled;
            var shell = isDisabled ? Palette.Get(PaletteColour.TextDisabled) : ToneColours.For(tone);
            var disc = Palette.Get(isDisabled ? PaletteColour.TextMuted : PaletteColour.TextPrimary);
            var drawList = ImGui.GetWindowDrawList();
            var radius = diameter * 0.5f;

            drawList.AddCircleFilled(centre, radius, ImGui.GetColorU32(Interaction.Shade(shell)));
            drawList.AddCircleFilled(centre, radius * DiscShare, ImGui.GetColorU32(disc));
            PaintNumber(centre, number, Palette.Get(PaletteColour.SurfaceCanvas));
        }

        private void PaintChoice(Vector2 centre, int number)
        {
            var isDisabled = Interaction.IsDisabled;
            var textColour = isDisabled ? PaletteColour.TextDisabled : PaletteColour.TextPrimary;
            var fill = Interaction.Shade(FieldStyle.Fill());
            PaintCircle(centre, fill, Palette.Get(PaletteColour.BorderDefault));
            PaintNumber(centre, number, Palette.Get(textColour));
        }

        private void PaintCircle(Vector2 centre, Vector4 fill, Vector4 outline)
        {
            var drawList = ImGui.GetWindowDrawList();
            var radius = diameter * 0.5f;
            var thickness = Scaled.Px(Tokens.BorderSize);
            drawList.AddCircleFilled(centre, radius, ImGui.GetColorU32(fill));
            drawList.AddCircle(centre, radius - (thickness * 0.5f), ImGui.GetColorU32(outline), 0, thickness);
        }

        private void PaintNumber(Vector2 centre, int number, Vector4 colour)
        {
            using var font = UiFonts.Push(textSize);
            Paint.CentredText(centre, colour, number.ToString());
        }
    }

    private static float MeasureDiameter(BallSize size, TextSize textSize)
    {
        using var font = UiFonts.Push(textSize);
        var designDiameter = size == BallSize.Small ? SmallDiameter : NormalDiameter;
        var textDiameter = ImGui.CalcTextSize(WidestNumber).X / LargestTextShare;
        return MathF.Round(MathF.Max(Scaled.Px(designDiameter), textDiameter));
    }

    private static Vector2 Reserve(float diameter)
    {
        ImGui.Dummy(new Vector2(diameter));
        return (ImGui.GetItemRectMin() + ImGui.GetItemRectMax()) * 0.5f;
    }

    private static void PaintRing(Vector2 centre, float diameter)
    {
        var thickness = Scaled.Px(RingThickness);
        var radius = (diameter * 0.5f) + (thickness * 0.5f);
        var colour = Palette.Get(PaletteColour.FeedbackSuccess);
        ImGui.GetWindowDrawList().AddCircle(centre, radius, ImGui.GetColorU32(colour), 0, thickness);
    }
}
