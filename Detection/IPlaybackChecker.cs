namespace MediaAwareSleepBlocker.Detection
{
    internal interface IPlaybackChecker
    {
        Task<bool> IsPlayingAsync();
    }
}
