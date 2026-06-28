using System;
using System.IO;
using System.Text.Json;

namespace CodexMeter.Services;

/// <summary>
/// Serialisable user preferences.
/// </summary>
public class SettingsData
{
    public int TintIndex { get; set; } = 0;
    public bool AutoRefreshEnabled { get; set; } = true;
    public int RefreshIntervalSeconds { get; set; } = 60;
    public bool ShowSparkUsage { get; set; } = true;
    public string MeterStyleName { get; set; } = "Circular";
    public bool LaunchAtStartup { get; set; } = false;
    public bool AlwaysOnTop { get; set; } = true;
}

/// <summary>
/// Manages loading and saving <see cref="SettingsData"/> to a JSON file
/// in <c>%APPDATA%\CodexMeter\settings.json</c>.
/// </summary>
public class SettingsService
{
    private static readonly string SettingsDirectory =
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "CodexMeter");

    private static readonly string SettingsFilePath =
        Path.Combine(SettingsDirectory, "settings.json");

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true
    };

    /// <summary>
    /// Loads settings from disk. Returns defaults when the file does not exist
    /// or cannot be deserialised.
    /// </summary>
    public SettingsData Load()
    {
        try
        {
            if (!File.Exists(SettingsFilePath))
            {
                return new SettingsData();
            }

            var json = File.ReadAllText(SettingsFilePath);
            return JsonSerializer.Deserialize<SettingsData>(json, JsonOptions) ?? new SettingsData();
        }
        catch
        {
            // Corrupted or unreadable file — fall back to defaults.
            return new SettingsData();
        }
    }

    /// <summary>
    /// Persists the given settings to disk, creating the directory if needed.
    /// </summary>
    public void Save(SettingsData data)
    {
        Directory.CreateDirectory(SettingsDirectory);

        var json = JsonSerializer.Serialize(data, JsonOptions);
        File.WriteAllText(SettingsFilePath, json);
    }
}
