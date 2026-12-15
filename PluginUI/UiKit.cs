using System.Collections.Generic;
using Dalamud.Interface;
using PluginUI.Fonts;
using PluginUI.Theme;

namespace PluginUI;

public static class UiKit
{
    public static void Initialise(IUiBuilder uiBuilder, IReadOnlyDictionary<string, string>? colourChanges = null)
    {
        Palette.Import(colourChanges);
        UiFonts.Build(uiBuilder.FontAtlas);
    }

    public static void Dispose()
    {
        UiFonts.Dispose();
        Palette.Reset();
    }
}
