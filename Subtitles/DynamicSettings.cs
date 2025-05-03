using System.Collections.Generic;
using System.IO;
using System.Text.Json;

public class DynamicSettings : IDisposable
{
    private static readonly DynamicSettings _instance = new DynamicSettings();
    public static DynamicSettings Current => _instance;

    private readonly string SettingsFilePath;
    private Dictionary<string, object> settings = new();

    private bool dirty = false;

    // Private constructor to prevent external instantiation
    private DynamicSettings()
    {
        // Ensure the settings file is in the executable path
        string executablePath = AppDomain.CurrentDomain.BaseDirectory;
        SettingsFilePath = Path.Combine(executablePath, "AppSettings.json");

        // Load settings on initialization
        LoadSettings();
    }

    // Load settings from the JSON file
    public void LoadSettings()
    {
        if (File.Exists(SettingsFilePath))
        {
            string json = File.ReadAllText(SettingsFilePath);
            settings = JsonSerializer.Deserialize<Dictionary<string, object>>(json) ?? new Dictionary<string, object>();
            dirty = false;
        }
    }

    // Save settings to the JSON file
    public void SaveSettings()
    {
        string json = JsonSerializer.Serialize(settings, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(SettingsFilePath, json);
        dirty = false;
    }

    public bool IsDirty => dirty;

    // Get a setting value by key
    public T? GetSetting<T>(string key)
    {
        if (settings.TryGetValue(key, out var value) && value is JsonElement jsonElement)
        {
            return JsonSerializer.Deserialize<T>(jsonElement.GetRawText());
        }
        return default;
    }

    // Set a setting value by key
    public void SetSetting<T>(string key, T value)
    {
        settings[key] = value!;
        dirty = true;
    }

    public void Dispose()
    {
        if(dirty)
        {
            SaveSettings();
        }
    }
}
