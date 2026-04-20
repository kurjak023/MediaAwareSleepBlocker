using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MediaAwareSleepBlocker.Detection
{
    internal sealed class SpotifyChecker : IPlaybackChecker
    {
        public Task<bool> IsPlayingAsync()
        {
            var procs = Process.GetProcessesByName("spotify");
            foreach (var p in procs)
            {
                try
                {
                    var title = p.MainWindowTitle;
                    if (string.IsNullOrWhiteSpace(title)) continue;

                    // Idle/paused: "Spotify" or "Spotify Premium"
                    // Playing:     "Artist – Song" or "Artist - Song"
                    if (title.Contains(" \u2013 ") || title.Contains(" - "))
                        return Task.FromResult(true);
                }
                catch { /* process may have exited between GetProcesses and access */ }
                finally { p.Dispose(); }
            }
            return Task.FromResult(false);
        }
    }
}
