using System;
using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface;
using Dalamud.Interface.Utility.Raii;
using PluginUI.Drawing;
using PluginUI.Fonts;
using PluginUI.Theme;

namespace PluginUI.Components;

public static class UiPagination
{
    private const int ButtonsPerSide = 2;

    public static bool Draw(string id, ref int page, int pageCount, string note = "")
    {
        using var idScope = ImRaii.PushId(id);

        var lastPage = Math.Max(pageCount, 1);
        var current = Math.Clamp(page, 1, lastPage);
        var chosen = current;
        var start = ImGui.GetCursorScreenPos();
        var available = MathF.Max(ImGui.GetContentRegionAvail().X, 1f);
        var height = Scaled.HeightFor(Tokens.ControlHeight);
        var controlsWidth = MeasureControls(height, current, lastPage);
        var noteSize = MeasureNote(note);
        var noteGap = note.Length > 0 ? Scaled.Px(Tokens.ControlGap) : 0f;
        var noteFits = controlsWidth + noteGap + noteSize.X <= available;
        var lineWidth = noteFits ? controlsWidth + noteGap + noteSize.X : controlsWidth;
        var left = start.X + MathF.Max((available - lineWidth) * 0.5f, 0f);

        using (ImRaii.Group())
        {
            ImGui.SetCursorScreenPos(new Vector2(left, start.Y));
            DrawControls(height, current, lastPage, ref chosen);
            DrawNote(note, noteSize, noteFits, new Vector2(left + controlsWidth + noteGap, start.Y), start.X, available, height);
        }

        if (chosen == current)
            return false;

        page = chosen;
        return true;
    }

    private static void DrawControls(float height, int current, int lastPage, ref int chosen)
    {
        var gap = Scaled.Px(Tokens.RowGap);
        var textGap = Scaled.Px(Tokens.ControlGap);

        using (ImRaii.Disabled(current <= 1))
        {
            if (UiIconButton.Draw("first", FontAwesomeIcon.AngleDoubleLeft, "First page"))
                chosen = 1;

            ImGui.SameLine(0f, gap);
            if (UiIconButton.Draw("previous", FontAwesomeIcon.AngleLeft, "Previous page"))
                chosen = current - 1;
        }

        ImGui.SameLine(0f, textGap);
        DrawPageText(height, current, lastPage);
        ImGui.SameLine(0f, textGap);

        using (ImRaii.Disabled(current >= lastPage))
        {
            if (UiIconButton.Draw("next", FontAwesomeIcon.AngleRight, "Next page"))
                chosen = current + 1;

            ImGui.SameLine(0f, gap);
            if (UiIconButton.Draw("last", FontAwesomeIcon.AngleDoubleRight, "Last page"))
                chosen = lastPage;
        }
    }

    private static void DrawPageText(float height, int current, int lastPage)
    {
        var textSize = MeasurePageText(current, lastPage);
        ImGui.Dummy(new Vector2(textSize.X, height));

        var min = ImGui.GetItemRectMin();
        var textTop = min.Y + ((height - textSize.Y) * 0.5f);
        var colour = Interaction.IsDisabled ? PaletteColour.TextDisabled : PaletteColour.TextSecondary;
        Paint.Text(new Vector2(min.X, textTop), Palette.Get(colour), $"Page {current} of {lastPage}");
    }

    private static void DrawNote(string note, Vector2 size, bool isBeside, Vector2 besideMin, float left, float available, float height)
    {
        if (note.Length == 0)
            return;

        var boxHeight = isBeside ? height : size.Y;
        if (isBeside)
        {
            ImGui.SetCursorScreenPos(besideMin);
        }
        else
        {
            var top = ImGui.GetCursorScreenPos().Y;
            var centredLeft = left + MathF.Max((available - size.X) * 0.5f, 0f);
            ImGui.SetCursorScreenPos(new Vector2(centredLeft, top));
        }

        var boxWidth = MathF.Min(size.X, available);
        ImGui.Dummy(new Vector2(boxWidth, boxHeight));

        using var font = UiFonts.Push(TextSize.Small);
        var min = ImGui.GetItemRectMin();
        var textTop = min.Y + ((boxHeight - size.Y) * 0.5f);
        Paint.FittedText(new Vector2(min.X, textTop), Palette.Get(PaletteColour.TextMuted), note, boxWidth);
    }

    private static float MeasureControls(float buttonSize, int current, int lastPage)
    {
        var sideWidth = (buttonSize * ButtonsPerSide) + Scaled.Px(Tokens.RowGap);
        var textWidth = MeasurePageText(current, lastPage).X + Scaled.Px(Tokens.ControlGap * 2f);
        return (sideWidth * 2f) + textWidth;
    }

    private static Vector2 MeasurePageText(int current, int lastPage) =>
        ImGui.CalcTextSize($"Page {current} of {lastPage}");

    private static Vector2 MeasureNote(string note)
    {
        using var font = UiFonts.Push(TextSize.Small);
        return ImGui.CalcTextSize(note);
    }
}
