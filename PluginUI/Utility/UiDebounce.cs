using System;

namespace PluginUI.Utility;

public static class UiDebounce
{
    private const int DefaultWindow = 500;

    public static bool TryStart(ref long lastMilliseconds, int windowMilliseconds = DefaultWindow)
    {
        var now = Environment.TickCount64;
        if (now - lastMilliseconds <= windowMilliseconds)
            return false;

        lastMilliseconds = now;
        return true;
    }
}
