namespace PluginUI.Theme;

internal sealed record PaletteGroup(string Title, string Note, string Count, PaletteEntry[] Entries)
{
    internal static readonly PaletteGroup Surfaces = new("Surfaces", "Backgrounds and containers", "7 colours",
    [
        new(PaletteColour.SurfaceCanvas, "Canvas"),
        new(PaletteColour.SurfaceSidebar, "Sidebar"),
        new(PaletteColour.SurfaceCard, "Card"),
        new(PaletteColour.SurfaceRaised, "Raised"),
        new(PaletteColour.SurfaceInput, "Input"),
        new(PaletteColour.SurfaceBadge, "Badge"),
        new(PaletteColour.SurfaceSelected, "Selected"),
    ]);

    internal static readonly PaletteGroup Accents = new("Accents & Brand", "Highlights and identity", "6 colours",
    [
        new(PaletteColour.AccentLavender, "Lavender"),
        new(PaletteColour.AccentViolet, "Violet"),
        new(PaletteColour.AccentOrchid, "Orchid"),
        new(PaletteColour.BrandPurple, "Purple"),
        new(PaletteColour.BrandDeepPurple, "Deep Purple"),
        new(PaletteColour.BrandGlow, "Glow"),
    ]);

    internal static readonly PaletteGroup Feedback = new("Feedback", "Success, warning and error states", "3 colours",
    [
        new(PaletteColour.FeedbackSuccess, "Success"),
        new(PaletteColour.FeedbackWarning, "Warning"),
        new(PaletteColour.FeedbackError, "Error"),
    ]);

    internal static readonly PaletteGroup Buttons = new("Buttons", "Actions and interaction states", "5 colours",
    [
        new(PaletteColour.ButtonPrimary, "Primary"),
        new(PaletteColour.ButtonSecondary, "Secondary"),
        new(PaletteColour.ButtonStart, "Start"),
        new(PaletteColour.ButtonCancel, "Cancel"),
        new(PaletteColour.ButtonSkip, "Skip"),
    ]);

    internal static readonly PaletteGroup Text = new("Text", "Typography and readability", "4 colours",
    [
        new(PaletteColour.TextPrimary, "Primary"),
        new(PaletteColour.TextSecondary, "Secondary"),
        new(PaletteColour.TextMuted, "Muted"),
        new(PaletteColour.TextDisabled, "Disabled"),
    ]);

    internal static readonly PaletteGroup Borders = new("Borders", "Outlines and dividers", "2 colours",
    [
        new(PaletteColour.BorderDefault, "Default"),
        new(PaletteColour.BorderSubtle, "Subtle"),
    ]);

    internal static readonly PaletteGroup Lanes = new("Lanes", "Race lanes, in lane order", "10 colours",
    [
        new(PaletteColour.Lane1, "Lane 1"),
        new(PaletteColour.Lane2, "Lane 2"),
        new(PaletteColour.Lane3, "Lane 3"),
        new(PaletteColour.Lane4, "Lane 4"),
        new(PaletteColour.Lane5, "Lane 5"),
        new(PaletteColour.Lane6, "Lane 6"),
        new(PaletteColour.Lane7, "Lane 7"),
        new(PaletteColour.Lane8, "Lane 8"),
        new(PaletteColour.Lane9, "Lane 9"),
        new(PaletteColour.Lane10, "Lane 10"),
    ]);
}
