using System;
using System.Collections.Generic;
using Dalamud.Interface;
using Dalamud.Interface.ManagedFontAtlas;
using PluginUI.Theme;

namespace PluginUI.Fonts;

public static class UiFonts
{
    private static readonly Dictionary<TextSize, IFontHandle> TextHandles = new();
    private static readonly Dictionary<IconSize, IFontHandle> IconHandles = new();
    private static readonly Dictionary<FontAwesomeIcon, string> Glyphs = new();

    public static IDisposable? Push(TextSize size)
    {
        if (!TextHandles.TryGetValue(size, out var handle))
            return null;

        return handle.Push();
    }

    internal static bool TryPushIcon(IconSize size, out IDisposable? font)
    {
        font = null;

        if (!IconHandles.TryGetValue(size, out var handle) || !handle.Available)
            return false;

        font = handle.Push();
        return true;
    }

    internal static string Glyph(FontAwesomeIcon icon)
    {
        if (Glyphs.TryGetValue(icon, out var glyph))
            return glyph;

        glyph = icon.ToIconString();
        Glyphs[icon] = glyph;
        return glyph;
    }

    internal static void Build(IFontAtlas atlas)
    {
        Dispose();

        AddText(atlas, TextSize.Display, Tokens.DisplayRatio);
        AddText(atlas, TextSize.Large, Tokens.LargeRatio);
        AddText(atlas, TextSize.Heading, Tokens.HeadingRatio);
        AddText(atlas, TextSize.Small, Tokens.SmallRatio);
        AddText(atlas, TextSize.Micro, Tokens.MicroRatio);

        AddIcons(atlas, IconSize.Small, Tokens.SmallIcon);
        AddIcons(atlas, IconSize.Medium, Tokens.MediumIcon);
        AddIcons(atlas, IconSize.Large, Tokens.LargeIcon);
        AddIcons(atlas, IconSize.Hero, Tokens.HeroIcon);
    }

    internal static void Dispose()
    {
        foreach (var handle in TextHandles.Values)
            handle.Dispose();

        foreach (var handle in IconHandles.Values)
            handle.Dispose();

        TextHandles.Clear();
        IconHandles.Clear();
    }

    private static void AddText(IFontAtlas atlas, TextSize size, float ratio)
    {
        TextHandles[size] = atlas.NewDelegateFontHandle(step =>
            step.OnPreBuild(toolkit => toolkit.AddDalamudDefaultFont(-ratio)));
    }

    private static void AddIcons(IFontAtlas atlas, IconSize size, float pixels)
    {
        var config = new SafeFontConfig { SizePx = pixels };
        IconHandles[size] = atlas.NewDelegateFontHandle(step =>
            step.OnPreBuild(toolkit => toolkit.AddFontAwesomeIconFont(config)));
    }
}
