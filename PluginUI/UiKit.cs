using System.Collections.Generic;
using Dalamud.Interface;
using PluginUI.Fonts;
using PluginUI.Theme;

namespace PluginUI;

public static class UiKit
{
    private static IUiBuilder? Builder;

    internal static bool ReducedMotion => Builder?.ShouldUseReducedMotion ?? false;

    public static void Initialise(IUiBuilder uiBuilder, IReadOnlyDictionary<string, string>? colourChanges = null)
    {
        Builder = uiBuilder;
        Palette.Import(colourChanges);
        UiFonts.Build(uiBuilder.FontAtlas);
    }

    public static void Dispose()
    {
        UiFonts.Dispose();
        Palette.Reset();
        Builder = null;
    }
}
