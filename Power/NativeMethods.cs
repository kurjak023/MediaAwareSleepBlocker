using System.Runtime.InteropServices;

namespace MediaAwareSleepBlocker.Power;

internal static class NativeMethods
{
    [DllImport("kernel32.dll", SetLastError = true)]
    internal static extern uint SetThreadExecutionState(uint esFlags);

    // Tells Windows this is a persistent request, not a one-shot.
    // Must be combined with other flags — never used alone.
    internal const uint ES_CONTINUOUS = 0x80000000;

    // Prevents the system from sleeping (but screen can still dim).
    internal const uint ES_SYSTEM_REQUIRED = 0x00000001;

    // Prevents the screen from dimming or turning off.
    // Use this too if you want to block screensaver during video.
    internal const uint ES_DISPLAY_REQUIRED = 0x00000002;

    // Legacy flag — prevents away mode on Media Center machines.
    // You almost certainly don't need this.
    internal const uint ES_AWAYMODE_REQUIRED = 0x00000040;
}
