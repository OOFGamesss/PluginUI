using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Textures;
using PluginUI.Drawing;

namespace PluginUI.Components;

public static class UiImage
{
    public static void Draw(ISharedImmediateTexture texture, Vector2 size)
    {
        ImGui.Dummy(Scaled.Px(size));
        Paint.Image(ImGui.GetItemRectMin(), ImGui.GetItemRectMax(), texture);
    }
}
