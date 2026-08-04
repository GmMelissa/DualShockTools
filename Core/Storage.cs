using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace DualShockTools.Core;

/// <summary>JSON-file-backed settings storage (port of the web localStorage wrapper).</summary>
public static class Storage
{
    private static readonly string FilePath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "DualShockTools",
        "settings.json");

    private static readonly object Lock = new();
    private static Dictionary<string, string> _values = new();
    private static bool _loaded;

    public static string GetString(string key)
    {
        lock (Lock)
        {
            EnsureLoaded();
            return _values.TryGetValue(key, out string value) ? value : null;
        }
    }

    public static void SetString(string key, string value)
    {
        lock (Lock)
        {
            EnsureLoaded();
            if (value == null)
                _values.Remove(key);
            else
                _values[key] = value;
            Save();
        }
    }

    public static void Remove(string key)
    {
        lock (Lock)
        {
            EnsureLoaded();
            if (_values.Remove(key))
                Save();
        }
    }

    public static bool GetBool(string key, bool defaultValue = false)
        => bool.TryParse(GetString(key), out bool value) ? value : defaultValue;

    public static void SetBool(string key, bool value) => SetString(key, value.ToString());

    public static int GetInt(string key, int defaultValue = 0)
        => int.TryParse(GetString(key), out int value) ? value : defaultValue;

    public static void SetInt(string key, int value) => SetString(key, value.ToString());

    public static T GetObject<T>(string key)
    {
        string json = GetString(key);
        if (string.IsNullOrEmpty(json)) return default;
        try { return JsonSerializer.Deserialize<T>(json); }
        catch { return default; }
    }

    public static void SetObject<T>(string key, T value)
        => SetString(key, value == null ? null : JsonSerializer.Serialize(value));

    public static string GetChangesStorageKey(string serialNumber)
        => string.IsNullOrEmpty(serialNumber) ? null : "changes_" + serialNumber;

    private static void EnsureLoaded()
    {
        if (_loaded) return;
        _loaded = true;
        try
        {
            if (File.Exists(FilePath))
            {
                string json = File.ReadAllText(FilePath);
                var data = JsonSerializer.Deserialize<Dictionary<string, string>>(json);
                _values = data ?? new Dictionary<string, string>();
            }
        }
        catch
        {
            _values = new Dictionary<string, string>();
        }
    }

    private static void Save()
    {
        try
        {
            string dir = Path.GetDirectoryName(FilePath);
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                Directory.CreateDirectory(dir);
            File.WriteAllText(FilePath, JsonSerializer.Serialize(_values, new JsonSerializerOptions { WriteIndented = true }));
        }
        catch
        {
            // best effort persistence
        }
    }
}
