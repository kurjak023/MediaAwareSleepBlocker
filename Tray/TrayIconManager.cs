using System.Reflection;

namespace MediaAwareSleepBlocker.Tray;

internal sealed class TrayIconManager : IDisposable
{
    private readonly NotifyIcon _notifyIcon;
    private readonly ToolStripMenuItem _statusItem;
    private readonly ToolStripMenuItem _toggleItem;
    private readonly Icon _iconActive;
    private readonly Icon _iconIdle;

    internal TrayIconManager(Action onToggle, Action onExit)
    {
        _iconActive = LoadIcon(playing: true);
        _iconIdle = LoadIcon(playing: false);

        _statusItem = new ToolStripMenuItem("Idle")
        {
            Enabled = false
        };

        _toggleItem = new ToolStripMenuItem("Disable", null,
            (_, _) => onToggle());

        var menu = new ContextMenuStrip();
        menu.Items.Add(_statusItem);
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add(_toggleItem);
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add(new ToolStripMenuItem("Exit", null, (_, _) => onExit()));

        _notifyIcon = new NotifyIcon
        {
            Text = "MediaAwareSleepBlocker",
            Icon = _iconIdle,
            Visible = true,
            ContextMenuStrip = menu
        };
    }

    // Called by SleepBlockerService.StateChanged on every tick
    internal void UpdateStatus(bool playing)
    {
        // NotifyIcon lives on the UI thread — marshal if called from timer thread
        if (Application.OpenForms.Count > 0)
        {
            Application.OpenForms[0]!.BeginInvoke(() => ApplyStatus(playing));
        }
        else
        {
            ApplyStatus(playing);
        }
    }

    internal void SetEnabled(bool enabled)
    {
        _toggleItem.Text = enabled ? "Disable" : "Enable";
        _notifyIcon.Text = enabled
            ? "MediaAwareSleepBlocker — active"
            : "MediaAwareSleepBlocker — disabled";
    }

    private void ApplyStatus(bool playing)
    {
        _statusItem.Text = playing ? "Playing — sleep blocked" : "Idle";
        _notifyIcon.Icon = playing ? _iconActive : _iconIdle;
        _notifyIcon.Text = playing
            ? "MediaAwareSleepBlocker — blocking sleep"
            : "MediaAwareSleepBlocker — idle";
    }

    private static Icon LoadIcon(bool playing)
    {
        var name = playing ? "MediaAwareSleepBlocker.Tray.Icons.icon_active.ico" : "MediaAwareSleepBlocker.Tray.Icons.icon_idle.ico";

        var stream = Assembly.GetExecutingAssembly()
                             .GetManifestResourceStream(name)!;

        return new Icon(stream);
    }

    public void Dispose()
    {
        _notifyIcon.Dispose();
        _iconActive.Dispose();
        _iconIdle.Dispose();
    }
}
