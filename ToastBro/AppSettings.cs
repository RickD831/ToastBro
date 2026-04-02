using System.IO;
using System.Text.Json;

namespace ToastBro;

public enum ScreenCorner { BottomRight, BottomLeft, TopRight, TopLeft }

public class AppSettings
{
    public int PopupDurationMs { get; set; } = 1800;
    public ScreenCorner Corner { get; set; } = ScreenCorner.BottomRight;
    public bool ScreenShake { get; set; } = false;
    public bool StartWithWindows { get; set; } = false;

    // Appearance
    public int PopupWidth { get; set; } = 510;   // height = width * 1.2
    public int ImageMargin { get; set; } = 8;
    public string? CustomImagePath { get; set; } = null;

    // Position
    public int EdgeMargin { get; set; } = 4;
    public int ImageVerticalOffset { get; set; } = 0;

    private static string SettingsPath =>
        Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "ToastBro", "settings.json");

    public static AppSettings Load()
    {
        try
        {
            if (File.Exists(SettingsPath))
            {
                var json = File.ReadAllText(SettingsPath);
                return JsonSerializer.Deserialize<AppSettings>(json) ?? new AppSettings();
            }
        }
        catch { }
        return new AppSettings();
    }

    public void Save()
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(SettingsPath)!);
            var json = JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(SettingsPath, json);
        }
        catch { }
    }
}
