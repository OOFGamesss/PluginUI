using System.Numerics;

namespace PluginUI.Theme;

internal static class Tokens
{
    internal const float DisplayRatio = 2.14f;
    internal const float LargeRatio = 1.71f;
    internal const float HeadingRatio = 1.29f;
    internal const float SmallRatio = 0.86f;
    internal const float MicroRatio = 0.75f;

    internal const float CompactScale = 0.8f;

    internal const float SmallIcon = 14f;
    internal const float MediumIcon = 15f;
    internal const float LargeIcon = 17f;
    internal const float HeroIcon = 36f;
    internal const float ButtonImage = 18f;

    internal const float HoverMix = 0.08f;
    internal const float PressMix = 0.12f;
    internal const float SelectedOpacity = 0.14f;
    internal const float DimOpacity = 0.6f;

    internal const float BorderSize = 1f;
    internal const float ScrollbarSize = 7f;
    internal const float ScrollbarRounding = 4f;

    internal const float SidebarWidth = 216f;
    internal const float StackWidth = 640f;
    internal const float SectionGap = 20f;
    internal const float ControlGap = 12f;
    internal const float LabelGap = 7f;
    internal const float RowGap = 4f;
    internal const float PageTop = 24f;
    internal const float PageEdge = 12f;

    internal const float FeatureRounding = 14f;
    internal const float PanelRounding = 10f;
    internal const float LargeControlRounding = 8f;
    internal const float ControlRounding = 5f;
    internal const float RowRounding = 4f;
    internal const float PopupRounding = 6f;

    internal const float LargeControlHeight = 44f;
    internal const float ControlHeight = 34f;
    internal const float SmallControlHeight = 24f;
    internal const float CheckboxSize = 20f;
    internal const float FieldPadding = 10f;
    internal const float TooltipWidth = 340f;
    internal const float DialogWidth = 474f;

    internal static readonly Vector2 FeaturePadding = new(24f, 20f);
    internal static readonly Vector2 PanelPadding = new(20f, 18f);
    internal static readonly Vector2 CompactPadding = new(16f, 14f);
    internal static readonly Vector2 DialogPadding = new(28f, 26f);
    internal static readonly Vector2 PopupPadding = new(10f, 8f);

    internal static float PageMargin(float contentWidth)
    {
        if (contentWidth >= 720f)
            return 40f;

        if (contentWidth >= 400f)
            return 24f;

        return 16f;
    }
}
