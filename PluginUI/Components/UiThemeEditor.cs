using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface;
using Dalamud.Interface.Utility.Raii;
using PluginUI.Drawing;
using PluginUI.Fonts;
using PluginUI.Layout;
using PluginUI.Theme;

namespace PluginUI.Components;

public static class UiThemeEditor
{
    private const float SwatchStackWidth = 280f;
    private const float HeaderStackWidth = 520f;

    private const string ThemeDescription = "27 theme colours · HEX · RGBA (0 to 255) · normalised (0 to 1)";
    private const string LanesDescription = "27 theme colours and 10 lane colours · HEX · RGBA (0 to 255) · normalised (0 to 1)";

    private static readonly Vector2 SwatchGap = new(8f, 5f);

    public static ThemeEditorResult Draw(string id, bool showLanes = false)
    {
        using var idScope = ImRaii.PushId(id);

        var result = DrawHeader(showLanes);
        if (result == ThemeEditorResult.Reset)
            Palette.Reset();

        using var columns = UiColumns.Begin("groups", [1f, 1f]);
        DrawGroup(PaletteGroup.Surfaces);
        DrawGroup(PaletteGroup.Accents);
        DrawGroup(PaletteGroup.Feedback);
        if (showLanes)
            DrawGroup(PaletteGroup.Lanes);

        columns.Next();
        DrawGroup(PaletteGroup.Buttons);
        DrawGroup(PaletteGroup.Text);
        DrawGroup(PaletteGroup.Borders);
        DrawPreview();
        return result;
    }

    private static ThemeEditorResult DrawHeader(bool showLanes)
    {
        var result = ThemeEditorResult.None;
        using var columns = UiColumns.Begin("header", [1f, 0f, 0f], HeaderStackWidth);

        using (ImRaii.PushStyle(ImGuiStyleVar.ItemSpacing, Scaled.Px(new Vector2(Tokens.ControlGap, Tokens.LabelGap))))
        {
            UiText.Draw("Theme colours", Tone.Primary, TextSize.Large);
            var description = showLanes ? LanesDescription : ThemeDescription;
            UiText.Draw(description, Tone.Muted, TextSize.Small);
        }

        columns.Next();
        if (UiButton.Draw("save", FontAwesomeIcon.Save, "Save theme", Variant.Primary, tooltip: "Keeps the colours you have changed."))
            result = ThemeEditorResult.Save;

        columns.Next();
        if (UiButton.Draw("reset", FontAwesomeIcon.Undo, "Reset colours", Variant.Secondary, tooltip: "Puts every colour back to the official palette."))
            result = ThemeEditorResult.Reset;

        return result;
    }

    private static void DrawGroup(PaletteGroup group)
    {
        using var card = UiCard.Begin(group.Title, CardStyle.Compact, group.Title, group.Note, group.Count);
        if (!card.Success)
            return;

        using var spacing = ImRaii.PushStyle(ImGuiStyleVar.ItemSpacing, Scaled.Px(SwatchGap));
        for (var i = 0; i < group.Entries.Length; i += 2)
        {
            using var rowId = ImRaii.PushId(i);
            using var row = UiColumns.Begin("row", [1f, 1f], SwatchStackWidth);
            PaletteSwatch.Draw(group.Entries[i]);

            row.Next();
            if (i + 1 < group.Entries.Length)
                PaletteSwatch.Draw(group.Entries[i + 1]);
        }
    }

    private static void DrawPreview()
    {
        using var card = UiCard.Begin("preview", CardStyle.Compact, "Theme preview", "Example button styles");
        if (!card.Success)
            return;

        using var row = UiColumns.Begin("buttons", [1f, 1f, 1f], SwatchStackWidth);
        UiButton.Draw("primary", FontAwesomeIcon.None, "Primary", Variant.Primary, ButtonSize.Large, true);

        row.Next();
        UiButton.Draw("start", FontAwesomeIcon.None, "Start", Variant.Success, ButtonSize.Large, true);

        row.Next();
        UiButton.Draw("cancel", FontAwesomeIcon.None, "Cancel", Variant.Danger, ButtonSize.Large, true);
    }
}
