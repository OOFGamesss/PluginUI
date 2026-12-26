using System;
using System.Globalization;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface;
using Dalamud.Interface.Utility.Raii;
using PluginUI.Drawing;
using PluginUI.Layout;
using PluginUI.Theme;

namespace PluginUI.Components;

public static class UiDateTimeField
{
    private const float SingleLineWidth = 560f;
    private const float NarrowestLine = 240f;
    private const string DateFormat = "ddd d MMM, HH:mm";

    private static readonly string[] MonthNames = CultureInfo.InvariantCulture.DateTimeFormat.AbbreviatedMonthNames[..12];

    public static bool Draw(string id, string label, ref DateTime utc)
    {
        using var idScope = ImRaii.PushId(id);
        var edited = AsUtc(utc);

        using (ImRaii.Group())
        {
            FieldStyle.DrawLabel(label);
            DrawParts(ref edited);
            DrawShortcuts(ref edited);
            UiText.Draw(Describe(edited), Tone.Accent);
        }

        if (edited == utc)
            return false;

        utc = edited;
        return true;
    }

    private static void DrawParts(ref DateTime value)
    {
        var isWide = ImGui.GetContentRegionAvail().X >= Scaled.Px(SingleLineWidth);
        if (isWide)
        {
            using var columns = UiColumns.Begin("parts", [1f, 1f, 1f, 1f, 1f], 0f);
            DrawDate(ref value, columns);
            columns.Next();
            DrawTime(ref value, columns);
            return;
        }

        using (var date = UiColumns.Begin("date", [1f, 1f, 1f], NarrowestLine))
            DrawDate(ref value, date);

        using (var time = UiColumns.Begin("time", [1f, 1f], NarrowestLine))
            DrawTime(ref value, time);
    }

    private static void DrawDate(ref DateTime value, UiColumns.Scope columns)
    {
        var day = value.Day;
        var daysInMonth = DateTime.DaysInMonth(value.Year, value.Month);
        if (UiNumberField.Draw("day", "Day", ref day, 1, daysInMonth))
            value = Change(value, value.Year, value.Month, day);

        columns.Next();
        DrawMonth(ref value);

        columns.Next();
        var year = value.Year;
        var thisYear = DateTime.UtcNow.Year;
        if (UiNumberField.Draw("year", "Year", ref year, thisYear, thisYear + 1))
            value = Change(value, year, value.Month, value.Day);
    }

    private static void DrawMonth(ref DateTime value)
    {
        using var combo = UiCombo.Begin("month", "Month", MonthNames[value.Month - 1]);
        if (!combo.Success)
            return;

        for (var i = 0; i < MonthNames.Length; i++)
        {
            var month = i + 1;
            if (combo.Option(MonthNames[i], month == value.Month))
                value = Change(value, value.Year, month, value.Day);
        }
    }

    private static void DrawTime(ref DateTime value, UiColumns.Scope columns)
    {
        var hour = value.Hour;
        if (UiNumberField.Draw("hour", "Hour", ref hour, 0, 23))
            value = value.AddHours(hour - value.Hour);

        columns.Next();
        var minute = value.Minute;
        if (UiNumberField.Draw("minute", "Minute", ref minute, 0, 59))
            value = value.AddMinutes(minute - value.Minute);
    }

    private static void DrawShortcuts(ref DateTime value)
    {
        if (UiButton.Draw("nextDay", FontAwesomeIcon.CalendarPlus, "+1 Day", Variant.Secondary))
            value = value.AddDays(1);

        UiWrap.BeforeButton(FontAwesomeIcon.CalendarWeek, "+1 Week");
        if (UiButton.Draw("nextWeek", FontAwesomeIcon.CalendarWeek, "+1 Week", Variant.Secondary))
            value = value.AddDays(7);

        UiWrap.BeforeButton(FontAwesomeIcon.Undo, "Next Hour");
        if (UiButton.Draw("nextHour", FontAwesomeIcon.Undo, "Next Hour", Variant.Secondary))
            value = WithoutSeconds(DateTime.UtcNow.AddHours(1));
    }

    private static DateTime Change(DateTime value, int year, int month, int day)
    {
        var allowedDay = Math.Min(day, DateTime.DaysInMonth(year, month));
        return new DateTime(year, month, allowedDay, value.Hour, value.Minute, 0, DateTimeKind.Utc);
    }

    private static DateTime WithoutSeconds(DateTime value) =>
        new(value.Year, value.Month, value.Day, value.Hour, value.Minute, 0, DateTimeKind.Utc);

    private static DateTime AsUtc(DateTime value) => value.Kind switch
    {
        DateTimeKind.Utc => value,
        DateTimeKind.Local => value.ToUniversalTime(),
        _ => DateTime.SpecifyKind(value, DateTimeKind.Utc),
    };

    private static string Describe(DateTime utc)
    {
        var local = utc.ToLocalTime();
        var isSameDay = local.Date == utc.Date;
        var serverText = utc.ToString(DateFormat, CultureInfo.InvariantCulture);
        var localText = local.ToString(isSameDay ? "HH:mm" : "ddd HH:mm", CultureInfo.InvariantCulture);
        return $"{serverText} ST  ({localText} Local Time)";
    }
}
