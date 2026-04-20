using MediaAwareSleepBlocker.Detection;

namespace MediaAwareSleepBlocker.Core;

internal sealed class PlaybackDetector
{
    private readonly IPlaybackChecker[] _checkers;

    internal PlaybackDetector(IEnumerable<IPlaybackChecker> checkers)
    {
        _checkers = checkers.ToArray();
    }

    internal async Task<bool> IsAnyMediaPlayingAsync()
    {
        foreach (var checker in _checkers)
        {
            try
            {
                if (await checker.IsPlayingAsync())
                    return true;
            }
            catch
            {
                // One checker failing shouldn't kill the others
            }
        }
        return false;
    }
}
