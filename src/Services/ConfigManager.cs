using System;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace FluentCleaner.Services;

public sealed class AppSettings
{
    [JsonPropertyName("includePath")]
    public string[] IncludePath { get; set; } = [];

    [JsonPropertyName("version")]
    public int Version { get; set; } = 8;

    [JsonPropertyName("theme")]
    public int Theme { get; set; } = 2;

    [JsonPropertyName("language")]
    public int Language { get; set; } = 0;

    [JsonPropertyName("themeColor")]
    public string ThemeColor { get; set; } = "#009faa";

    [JsonPropertyName("AutoRunEnabled")]
    public string AutoRunEnabled { get; set; } = "False";

    [JsonPropertyName("closeEvent")]
    public int CloseEvent { get; set; }

    [JsonPropertyName("update")]
    public int Update { get; set; }

    [JsonPropertyName("AutoCleanEnabled")]
    public string AutoCleanEnabled { get; set; } = "False";

    [JsonPropertyName("AutoCleanMode")]
    public int AutoCleanMode { get; set; }

    [JsonPropertyName("AutoCleanTime")]
    public int AutoCleanTime { get; set; } = 1;

    [JsonPropertyName("AutoCleanRoom")]
    public int AutoCleanRoom { get; set; } = 1;

    [JsonPropertyName("AutoUpdate")]
    public string AutoUpdate { get; set; } = "2025-06-21";

    [JsonPropertyName("LastCleanTime")]
    public string LastCleanTime { get; set; } = "2025-06-27";
}

public static class ConfigManager
{
    private static readonly JsonSerializerOptions _jsonOptions = new()
    {
        WriteIndented = true
    };

    private static readonly string _settingsPath = Path.Combine(AppContext.BaseDirectory, "Tools", "settings.json");

    private static AppSettings? _cached;

    public static AppSettings Load()
    {
        if (_cached is not null) return _cached;

        if (File.Exists(_settingsPath))
        {
            var json = File.ReadAllText(_settingsPath);
            try
            {
                _cached = JsonSerializer.Deserialize<AppSettings>(json, _jsonOptions) ?? new AppSettings();
            }
            catch (JsonException)
            {
                _cached = LoadFromLegacyOrDefault(json);
                Save(_cached);
            }
        }
        else
        {
            _cached = new AppSettings();
            Save(_cached);
        }
        return _cached;
    }

    public static void Save(AppSettings settings)
    {
        _cached = settings;
        var dir = Path.GetDirectoryName(_settingsPath);
        if (dir is not null && !Directory.Exists(dir))
            Directory.CreateDirectory(dir);
        File.WriteAllText(_settingsPath, JsonSerializer.Serialize(settings, _jsonOptions));
    }

    public static void Reload()
    {
        _cached = null;
        Load();
    }

    private static AppSettings LoadFromLegacyOrDefault(string json)
    {
        var settings = new AppSettings();
        try
        {
            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;
            if (root.TryGetProperty("language", out var languageProp))
            {
                if (languageProp.ValueKind == JsonValueKind.Number && languageProp.TryGetInt32(out var langInt))
                    settings.Language = langInt is 1 ? 1 : 0;
                else if (languageProp.ValueKind == JsonValueKind.String)
                    settings.Language = MapLegacyLanguage(languageProp.GetString());
            }
        }
        catch
        {
            // keep defaults
        }
        return settings;
    }

    private static int MapLegacyLanguage(string? value)
    {
        if (string.IsNullOrWhiteSpace(value)) return 0;
        return value.Contains("English", StringComparison.OrdinalIgnoreCase) ? 1 : 0;
    }
}

