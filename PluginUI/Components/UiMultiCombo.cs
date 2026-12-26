using System.Collections.Generic;
using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Utility.Raii;
using PluginUI.Drawing;
using PluginUI.Theme;

namespace PluginUI.Components;

public static class UiMultiCombo
{
    public static bool Draw(
        string id,
        string label,
        IReadOnlyList<string> options,
        HashSet<string> selected,
        string emptyText = "Any",
        ComboStyle style = ComboStyle.Filled,
        string tooltip = "")
    {
        var value = DescribeSelection(selected, emptyText);
        using var combo = UiCombo.Begin(id, label, value, style, tooltip);
        if (!combo.Success)
            return false;

        var changed = DrawEmptyOption(selected, emptyText);
        for (var i = 0; i < options.Count; i++)
        {
            using var optionId = ImRaii.PushId(i);
            if (DrawOption(options[i], selected))
                changed = true;
        }

        return changed;
    }

    private static bool DrawEmptyOption(HashSet<string> selected, string emptyText)
    {
        using var optionId = ImRaii.PushId("##empty");
        var isEmpty = selected.Count == 0;
        if (!UiCombo.DrawTickOption(emptyText, isEmpty) || isEmpty)
            return false;

        selected.Clear();
        return true;
    }

    private static bool DrawOption(string option, HashSet<string> selected)
    {
        var isSelected = selected.Contains(option);
        if (!UiCombo.DrawTickOption(option, isSelected))
            return false;

        if (isSelected)
            selected.Remove(option);
        else
            selected.Add(option);

        return true;
    }

    private static string DescribeSelection(HashSet<string> selected, string emptyText)
    {
        if (selected.Count == 0)
            return emptyText;

        if (selected.Count > 1)
            return $"{selected.Count} selected";

        foreach (var option in selected)
            return option;

        return emptyText;
    }
}
