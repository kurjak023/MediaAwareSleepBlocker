using MediaAwareSleepBlocker.Power;

namespace MediaAwareSleepBlocker.Power;

internal sealed class WakeLockManager : IDisposable
{
    private bool _isAsserted;
    private bool _disposed;

    // Assert — blocks sleep AND screen dimming.
    // Safe to call repeatedly; skips the kernel call if already asserted.
    internal void Assert()
    {
        ObjectDisposedException.ThrowIf(_disposed, this);

        if (_isAsserted) return;

        var result = NativeMethods.SetThreadExecutionState(NativeMethods.ES_CONTINUOUS | NativeMethods.ES_SYSTEM_REQUIRED | NativeMethods.ES_DISPLAY_REQUIRED);

        if (result == 0)
            throw new InvalidOperationException("SetThreadExecutionState failed — returned 0. " 
                + $"LastError: {System.Runtime.InteropServices.Marshal.GetLastWin32Error()}");

        _isAsserted = true;
    }

    // Release — hands power management fully back to Windows.
    // Safe to call repeatedly; skips the kernel call if already released.
    internal void Release()
    {
        ObjectDisposedException.ThrowIf(_disposed, this);

        if (!_isAsserted) return;

        NativeMethods.SetThreadExecutionState(NativeMethods.ES_CONTINUOUS);

        _isAsserted = false;
    }

    public bool IsAsserted => _isAsserted;

    public void Dispose()
    {
        if (_disposed) return;
        if (_isAsserted)
            NativeMethods.SetThreadExecutionState(NativeMethods.ES_CONTINUOUS);
        _disposed = true;
    }
}
