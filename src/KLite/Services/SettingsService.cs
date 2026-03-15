using System.IO;
using System.Text.Json;
using KLite.Models;
using Microsoft.Win32;

namespace KLite.Services;

public class SettingsService
{
    private static readonly string SettingsDir = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "KLite");

    private static readonly string SettingsPath = Path.Combine(SettingsDir, "settings.json");

    public AppSettings Settings { get; private set; }

    public SettingsService()
    {
        Settings = Load();
    }

    private static AppSettings Load()
    {
        try
        {
            if (File.Exists(SettingsPath))
            {
                var json = File.ReadAllText(SettingsPath);
                return JsonSerializer.Deserialize<AppSettings>(json) ?? new AppSettings();
            }
        }
        catch
        {
            // Corrupted settings — fall back to defaults
        }

        return new AppSettings();
    }

    public void Save()
    {
        Directory.CreateDirectory(SettingsDir);
        var json = JsonSerializer.Serialize(Settings, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(SettingsPath, json);
    }

    public void SetLaunchOnStartup(bool enable)
    {
        Settings.LaunchOnStartup = enable;
        Save();

        using var key = Registry.CurrentUser.OpenSubKey(
            @"SOFTWARE\Microsoft\Windows\CurrentVersion\Run", true);
        if (key == null) return;

        if (enable)
        {
            var exePath = Environment.ProcessPath ?? "";
            key.SetValue("KLite", $"\"{exePath}\"");
        }
        else
        {
            key.DeleteValue("KLite", false);
        }
    }
}
