using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Textures.TextureWraps;
using PluginUI.Drawing;
using PluginUI.Theme;

namespace PluginUI.Components;

public static class UiCircleImage
{
    private const float BorderScale = 1.16f;

    public static void Draw(IDalamudTextureWrap? image, float diameter)
    {
        ImGui.Dummy(new Vector2(Scaled.Px(diameter)));

        var min = ImGui.GetItemRectMin();
        var max = ImGui.GetItemRectMax();
        if (image != null)
        {
            Paint.CircleImage(min, max, image);
            return;
        }

        var centre = (min + max) * 0.5f;
        Paint.Dot(centre, diameter, Palette.Get(PaletteColour.SurfaceRaised));
    }

    public static void DrawBorder(IDalamudTextureWrap border)
    {
        var min = ImGui.GetItemRectMin();
        var max = ImGui.GetItemRectMax();
        var centre = (min + max) * 0.5f;
        var halfSize = (max - min) * (0.5f * BorderScale);
        Paint.Image(centre - halfSize, centre + halfSize, border);
    }
}
