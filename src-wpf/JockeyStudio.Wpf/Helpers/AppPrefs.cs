using System.IO;
using System.Text.Json;

namespace JockeyStudio.Wpf.Helpers;

/// <summary>Small app-wide preferences (theme, deck zoom, view mode, and the
/// Auto-Play master toggle) stored separately from playlist/session state.
/// Loaded once at startup; writes are atomic.</summary>
public static class AppPrefs
{
    private sealed class PrefsData
    {
        public string Theme { get; set; } = "system";
        public double Zoom { get; set; } = 1.0;
        public bool ListView { get; set; }
        public bool AutoPlayEnabled { get; set; }
        public double WindowWidth { get; set; } = 1500;
        public double WindowHeight { get; set; } = 900;
    }

    private static readonly string SettingsPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "com.jockeystudio.app", "app-settings.json");

    public static ThemeMode Theme { get; private set; } = ThemeMode.System;
    public static double Zoom { get; private set; } = 1.0;
    public static bool ListView { get; private set; }
    public static bool AutoPlayEnabled { get; private set; }
    public static double WindowWidth { get; private set; } = 1500;
    public static double WindowHeight { get; private set; } = 900;

    static AppPrefs()
    {
        try
        {
            if (!File.Exists(SettingsPath)) return;
            var data = JsonSerializer.Deserialize<PrefsData>(File.ReadAllText(SettingsPath));
            if (data == null) return;
            Theme = Enum.TryParse(data.Theme, ignoreCase: true, out ThemeMode t) ? t : ThemeMode.System;
            if (data.Zoom > 0) Zoom = Math.Clamp(data.Zoom, 0.5, 1.8);
            ListView = data.ListView;
            AutoPlayEnabled = data.AutoPlayEnabled;
            if (double.IsFinite(data.WindowWidth) && data.WindowWidth >= 960)
                WindowWidth = data.WindowWidth;
            if (double.IsFinite(data.WindowHeight) && data.WindowHeight >= 600)
                WindowHeight = data.WindowHeight;
        }
        catch
        {
            // keep defaults on any read error
        }
    }

    public static void SetTheme(ThemeMode mode)
    {
        Theme = mode;
        Save(CurrentPrefs());
    }

    public static void SetZoom(double zoom)
    {
        Zoom = zoom;
        Save(CurrentPrefs());
    }

    public static void SetListView(bool listView)
    {
        ListView = listView;
        Save(CurrentPrefs());
    }

    public static void SetAutoPlayEnabled(bool enabled)
    {
        AutoPlayEnabled = enabled;
        Save(CurrentPrefs());
    }

    public static void SetWindowSize(double width, double height)
    {
        if (!double.IsFinite(width) || !double.IsFinite(height)) return;
        WindowWidth = Math.Max(960, width);
        WindowHeight = Math.Max(600, height);
        Save(CurrentPrefs());
    }

    private static PrefsData CurrentPrefs() => new()
    {
        Theme = Theme.ToString().ToLowerInvariant(),
        Zoom = Zoom,
        ListView = ListView,
        AutoPlayEnabled = AutoPlayEnabled,
        WindowWidth = WindowWidth,
        WindowHeight = WindowHeight,
    };

    private static void Save(PrefsData data)
    {
        try
        {
            string? dir = Path.GetDirectoryName(SettingsPath);
            if (string.IsNullOrEmpty(dir)) return;
            Directory.CreateDirectory(dir);
            File.WriteAllText(SettingsPath, JsonSerializer.Serialize(data));
        }
        catch
        {
            // a failed pref write must never bring the app down
        }
    }
}