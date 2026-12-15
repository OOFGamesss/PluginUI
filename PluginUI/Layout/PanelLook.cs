using System.Numerics;

namespace PluginUI.Layout;

internal readonly record struct PanelLook(Vector4 Fill, Vector2 Padding, float Rounding, float Gap, bool HasOutline, bool HasAccent);
