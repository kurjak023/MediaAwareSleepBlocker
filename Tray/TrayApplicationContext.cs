using MediaAwareSleepBlocker.Config;
using MediaAwareSleepBlocker.Core;
using MediaAwareSleepBlocker.Detection;
using MediaAwareSleepBlocker.Power;

namespace MediaAwareSleepBlocker.Tray;

internal sealed class TrayApplicationContext : ApplicationContext
{
    private readonly SleepBlockerService _service;
    private readonly TrayIconManager _tray;
    private readonly AppSettings _settings;
    private bool _enabled;

    internal TrayApplicationContext()
    {
        _settings = AppSettings.Load();
        _enabled = _settings.IsEnabled;

        var checkers = new IPlaybackChecker[]
        {
            new SpotifyChecker(),
            new WindowsMediaChecker(),
        };

        var detector = new PlaybackDetector(checkers);
        var wakeLock = new WakeLockManager();

        _service = new SleepBlockerService(detector, wakeLock, _settings);
        _tray = new TrayIconManager(onToggle: Toggle, onExit: Exit);

        _service.StateChanged += _tray.UpdateStatus;
        _service.Start();

        _tray.SetEnabled(_enabled);
    }

    private void Toggle()
    {
        _enabled = !_enabled;
        _settings.IsEnabled = _enabled;
        _settings.Save();
        _tray.SetEnabled(_enabled);

        if (_enabled)
            _service.Start();
        else
            _service.Stop();
    }

    private void Exit()
    {
        _service.Dispose();
        _tray.Dispose();
        Application.Exit();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _service.Dispose();
            _tray.Dispose();
        }
        base.Dispose(disposing);
    }
}
