using Dalamud.Interface;
using Dalamud.Interface.Textures;

namespace PluginUI.Components;

internal readonly record struct ButtonContent(FontAwesomeIcon Icon, ISharedImmediateTexture? Image, string Label)
{
    internal bool HasPicture => Image != null || Icon != FontAwesomeIcon.None;
}
