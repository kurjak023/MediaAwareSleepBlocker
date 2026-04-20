using Windows.Media.Control;

namespace MediaAwareSleepBlocker.Detection;

public class WindowsMediaChecker : IPlaybackChecker
{
    // App IDs for the processes we care about
    private static readonly HashSet<string> _targetApps = new(StringComparer.OrdinalIgnoreCase)
    {
        "Microsoft.ZuneVideo_8wekyb3d8bbwe!Microsoft.ZuneVideo",  // Movies & TV
        "Microsoft.ZuneMusic_8wekyb3d8bbwe!Microsoft.ZuneMusic",  // Groove (legacy)
        "wmplayer.exe",                                           // Windows Media Player
    };

    public async Task<bool> IsPlayingAsync()
    {
        try
        {
            var manager = await GlobalSystemMediaTransportControlsSessionManager.RequestAsync();

            var sessions = manager.GetSessions();
            foreach (var session in sessions)
            {
                // Optionally scope to known apps — remove the filter
                // to catch ANY playing media (browser, etc.)
                if (!_targetApps.Contains(session.SourceAppUserModelId))
                    continue;

                var info = session.GetPlaybackInfo();
                if (info?.PlaybackStatus ==
                    GlobalSystemMediaTransportControlsSessionPlaybackStatus.Playing)
                {
                    return true;
                }
            }
        }
        catch { /* SMTC unavailable on older builds */ }

        return false;
    }
}
