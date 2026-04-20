using System.Text.Json;

namespace MediaAwareSleepBlocker.Config;

public class AppSettings
{
    public int PollIntervalSeconds { get; set; } = 5;
    public bool IsEnabled { get; set; } = true;
    public bool ScopeToKnownApps { get; set; } = true;

    private static string GetFilePath()
    {
        var folder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "MediaAwareSleepBlocker");

        Directory.CreateDirectory(folder);
        return Path.Combine(folder, "settings.json");
    }

    public static AppSettings Load()
    {
        var path = GetFilePath();
        if (!File.Exists(path)) return new AppSettings();

        try
        {
            return JsonSerializer.Deserialize<AppSettings>(File.ReadAllText(path))
                   ?? new AppSettings();
        }
        catch
        {
            return new AppSettings();
        }
    }

    public void Save()
    {
        File.WriteAllText(GetFilePath(), JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true }));
    }
}
