using System;
using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Textures;
using Dalamud.Interface.Utility.Raii;
using PluginUI.Drawing;
using PluginUI.Fonts;
using PluginUI.Theme;

namespace PluginUI.Components;

public static class UiRaceTrack
{
    private const string WinnerText = "WINNER!";
    private const float LaneHeight = 46f;
    private const float LaneGap = 6f;
    private const float RunnerInset = 3f;
    private const float RunnerDotSize = 26f;
    private const float LabelShare = 0.3f;
    private const float SquareSize = 6f;
    private const int SquareColumns = 5;
    private const float GlideSeconds = 1.5f;

    public static void Draw(string id, ReadOnlySpan<UiRaceLane> lanes, int finishLine, ISharedImmediateTexture? runner)
    {
        using var idScope = ImRaii.PushId(id);
        using var spacing = ImRaii.PushStyle(ImGuiStyleVar.ItemSpacing, Scaled.Px(new Vector2(Tokens.ControlGap, LaneGap)));

        var width = MathF.Max(ImGui.GetContentRegionAvail().X, 1f);
        var labelWidth = MathF.Min(MeasureLabels(lanes), width * LabelShare);

        for (var index = 0; index < lanes.Length; index++)
        {
            using var laneId = ImRaii.PushId(index);
            DrawLane(lanes[index], index + 1, Math.Max(finishLine, 1), width, labelWidth, runner);
        }
    }

    private static float MeasureLabels(ReadOnlySpan<UiRaceLane> lanes)
    {
        using var font = UiFonts.Push(TextSize.Small);
        var widest = 0f;
        foreach (var lane in lanes)
            widest = MathF.Max(widest, ImGui.CalcTextSize(lane.Label).X);

        return widest;
    }

    private static void DrawLane(UiRaceLane lane, int number, int finishLine, float width, float labelWidth, ISharedImmediateTexture? runner)
    {
        var height = Scaled.HeightFor(LaneHeight);
        ImGui.Dummy(new Vector2(width, height));

        var min = ImGui.GetItemRectMin();
        var trackMin = new Vector2(min.X + labelWidth + Scaled.Px(Tokens.ControlGap), min.Y);
        var trackMax = new Vector2(min.X + width, min.Y + height);
        var colour = Palette.Lane(number);

        var labelFits = PaintLabel(min, height, lane.Label, labelWidth, colour);
        if (!labelFits)
            UiTooltip.ForLastItem(lane.Label);

        Paint.Fill(trackMin, trackMax, Palette.Get(PaletteColour.SurfaceInput), Tokens.ControlRounding);
        var finishLeft = PaintFinish(trackMin, trackMax);
        Paint.Outline(trackMin, trackMax, colour, Tokens.ControlRounding);

        var progress = Glide(lane.Position) / finishLine;
        PaintRunner(lane, trackMin, trackMax, finishLeft, progress, colour, runner);

        if (lane.Position >= finishLine)
            PaintWinner(trackMin, trackMax);
    }

    private static bool PaintLabel(Vector2 min, float height, string label, float width, Vector4 colour)
    {
        using var font = UiFonts.Push(TextSize.Small);
        var top = min.Y + ((height - ImGui.GetTextLineHeight()) * 0.5f);
        Paint.FittedText(new Vector2(min.X, top), colour, label, width);
        return Paint.Fits(label, width);
    }

    private static float PaintFinish(Vector2 trackMin, Vector2 trackMax)
    {
        var square = Scaled.Px(SquareSize);
        var border = Scaled.Px(Tokens.BorderSize);
        var right = trackMax.X - Scaled.Px(Tokens.ControlRounding);
        var left = right - (square * SquareColumns);
        var top = trackMin.Y + border;
        var bottom = trackMax.Y - border;
        var light = Palette.Get(PaletteColour.TextPrimary);
        var dark = Palette.Get(PaletteColour.SurfaceCanvas);
        var rowCount = (int)MathF.Ceiling((bottom - top) / square);

        for (var row = 0; row < rowCount; row++)
        {
            for (var column = 0; column < SquareColumns; column++)
            {
                var isLight = (row + column) % 2 == 0;
                var squareMin = new Vector2(left + (column * square), top + (row * square));
                var squareMax = new Vector2(squareMin.X + square, MathF.Min(squareMin.Y + square, bottom));
                Paint.Fill(squareMin, squareMax, isLight ? light : dark, 0f);
            }
        }

        return left;
    }

    private static float Glide(int position)
    {
        var storage = ImGui.GetStateStorage();
        var fromKey = ImGui.GetID("##from");
        var targetKey = ImGui.GetID("##target");
        var elapsedKey = ImGui.GetID("##elapsed");

        var from = storage.GetFloat(fromKey, position);
        var target = storage.GetFloat(targetKey, position);
        var elapsed = storage.GetFloat(elapsedKey, GlideSeconds) + ImGui.GetIO().DeltaTime;

        if (target != position)
        {
            from = Ease(from, target, elapsed);
            target = position;
            elapsed = 0f;
        }

        if (UiKit.ReducedMotion)
            elapsed = GlideSeconds;

        elapsed = MathF.Min(elapsed, GlideSeconds);
        storage.SetFloat(fromKey, from);
        storage.SetFloat(targetKey, target);
        storage.SetFloat(elapsedKey, elapsed);
        return Ease(from, target, elapsed);
    }

    private static float Ease(float from, float target, float elapsed)
    {
        var time = Math.Clamp(elapsed / GlideSeconds, 0f, 1f);
        var eased = 1f - MathF.Pow(1f - time, 3f);
        return from + ((target - from) * eased);
    }

    private static void PaintRunner(
        UiRaceLane lane,
        Vector2 trackMin,
        Vector2 trackMax,
        float finishLeft,
        float progress,
        Vector4 colour,
        ISharedImmediateTexture? runner)
    {
        var size = trackMax.Y - trackMin.Y - Scaled.Px(RunnerInset * 2f);
        var startX = trackMin.X + Scaled.Px(RunnerInset) + (size * 0.5f);
        var finishX = MathF.Max(finishLeft + (Scaled.Px(SquareSize * SquareColumns) * 0.5f) - (size * 0.25f), startX);
        var centreX = startX + ((finishX - startX) * Math.Clamp(progress, 0f, 1f));
        var centre = new Vector2(centreX, (trackMin.Y + trackMax.Y) * 0.5f);

        if (runner != null)
        {
            var halfSize = new Vector2(size * 0.5f);
            Paint.Image(centre - halfSize, centre + halfSize, runner);
            return;
        }

        using var font = UiFonts.Push(TextSize.Small);
        Paint.Dot(centre, RunnerDotSize, colour);
        Paint.CentredText(centre, Palette.Get(PaletteColour.SurfaceCanvas), lane.Position.ToString());
    }

    private static void PaintWinner(Vector2 trackMin, Vector2 trackMax)
    {
        var size = UiBadge.MeasureStatus(WinnerText);
        var centre = (trackMin + trackMax) * 0.5f;
        UiBadge.PaintStatus(centre - (size * 0.5f), size, WinnerText, Tone.Success);
    }
}
