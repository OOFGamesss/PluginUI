using System;
using System.Collections.Generic;
using Dalamud.Interface;
using Dalamud.Interface.ManagedFontAtlas;
using PluginUI.Drawing;
using PluginUI.Layout;
using PluginUI.Theme;

namespace PluginUI.Fonts;

public static class UiFonts
{
    private static readonly Dictionary<TextSize, IFontHandle> TextHandles = new();
    private static readonly Dictionary<IconSize, IFontHandle> IconHandles = new();
    private static readonly Dictionary<TextSize, IFontHandle> CompactTextHandles = new();
    private static readonly Dictionary<IconSize, IFontHandle> CompactIconHandles = new();
    private static readonly Dictionary<FontAwesomeIcon, string> Glyphs = new();
    private static IFontAtlas? Atlas;
    private static bool NeedsCompact;

    private static bool IsCompact => Scaled.Window == WindowScale.Compact;

    public static IDisposable? Push(TextSize size)
    {
        var handles = IsCompact ? CompactTextHandles : TextHandles;
        if (!handles.TryGetValue(size, out var handle))
            return null;

        return handle.Push();
    }

    internal static bool TryPushIcon(IconSize size, out IDisposable? font)
    {
        font = null;

        var handles = IsCompact ? CompactIconHandles : IconHandles;
        if (!handles.TryGetValue(size, out var handle) || !handle.Available)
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
        Atlas = atlas;

        AddTextSizes(atlas, TextHandles, 1f);
        AddIconSizes(atlas, IconHandles, 1f);

        if (NeedsCompact)
            BuildCompact(atlas);
    }

    internal static void RequireCompact()
    {
        NeedsCompact = true;

        var isBuilt = CompactTextHandles.Count > 0;
        if (Atlas == null || isBuilt)
            return;

        BuildCompact(Atlas);
    }

    internal static void Dispose()
    {
        DisposeAll(TextHandles.Values);
        DisposeAll(IconHandles.Values);
        DisposeAll(CompactTextHandles.Values);
        DisposeAll(CompactIconHandles.Values);

        TextHandles.Clear();
        IconHandles.Clear();
        CompactTextHandles.Clear();
        CompactIconHandles.Clear();
        Atlas = null;
    }

    private static void BuildCompact(IFontAtlas atlas)
    {
        AddText(atlas, CompactTextHandles, TextSize.Body, Tokens.CompactScale);
        AddTextSizes(atlas, CompactTextHandles, Tokens.CompactScale);
        AddIconSizes(atlas, CompactIconHandles, Tokens.CompactScale);
    }

    private static void AddTextSizes(IFontAtlas atlas, Dictionary<TextSize, IFontHandle> handles, float scale)
    {
        AddText(atlas, handles, TextSize.Display, Tokens.DisplayRatio * scale);
        AddText(atlas, handles, TextSize.Large, Tokens.LargeRatio * scale);
        AddText(atlas, handles, TextSize.Heading, Tokens.HeadingRatio * scale);
        AddText(atlas, handles, TextSize.Small, Tokens.SmallRatio * scale);
        AddText(atlas, handles, TextSize.Micro, Tokens.MicroRatio * scale);
    }

    private static void AddIconSizes(IFontAtlas atlas, Dictionary<IconSize, IFontHandle> handles, float scale)
    {
        AddIcons(atlas, handles, IconSize.Small, Tokens.SmallIcon * scale);
        AddIcons(atlas, handles, IconSize.Medium, Tokens.MediumIcon * scale);
        AddIcons(atlas, handles, IconSize.Large, Tokens.LargeIcon * scale);
        AddIcons(atlas, handles, IconSize.Hero, Tokens.HeroIcon * scale);
    }

    private static void AddText(IFontAtlas atlas, Dictionary<TextSize, IFontHandle> handles, TextSize size, float ratio)
    {
        handles[size] = atlas.NewDelegateFontHandle(step =>
            step.OnPreBuild(toolkit => toolkit.AddDalamudDefaultFont(-ratio)));
    }

    private static void AddIcons(IFontAtlas atlas, Dictionary<IconSize, IFontHandle> handles, IconSize size, float pixels)
    {
        var config = new SafeFontConfig { SizePx = pixels };
        handles[size] = atlas.NewDelegateFontHandle(step =>
            step.OnPreBuild(toolkit => toolkit.AddFontAwesomeIconFont(config)));
    }

    private static void DisposeAll(IEnumerable<IFontHandle> handles)
    {
        foreach (var handle in handles)
            handle.Dispose();
    }
}
