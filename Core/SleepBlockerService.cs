using MediaAwareSleepBlocker.Config;
using MediaAwareSleepBlocker.Power;

namespace MediaAwareSleepBlocker.Core;

internal sealed class SleepBlockerService : IDisposable
{
    private readonly PlaybackDetector _detector;
    private readonly WakeLockManager _wakeLock;
    private readonly AppSettings _settings;
    private System.Threading.Timer? _timer; 
    private bool _disposed;

    // Tray icon listens to this to update its icon and tooltip
    internal event Action<bool>? StateChanged;

    internal SleepBlockerService(PlaybackDetector detector, WakeLockManager wakeLock, AppSettings settings)
    {
        _detector = detector;
        _wakeLock = wakeLock;
        _settings = settings;
    }

    internal void Start()
    {
        if (!_settings.IsEnabled) return;

        _timer = new System.Threading.Timer(
            async _ => await TickAsync(),
            null,
            TimeSpan.Zero,                                        // fire immediately on start
            TimeSpan.FromSeconds(_settings.PollIntervalSeconds));
    }

    internal void Stop()
    {
        _timer?.Dispose();
        _timer = null;
        _wakeLock.Release();
        StateChanged?.Invoke(false);
    }

    private async Task TickAsync()
    {
        if (_disposed) return;

        var playing = await _detector.IsAnyMediaPlayingAsync();

        if (playing)
            _wakeLock.Assert();
        else
            _wakeLock.Release();

        StateChanged?.Invoke(playing);
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        Stop();
        _wakeLock.Dispose();
    }
}
