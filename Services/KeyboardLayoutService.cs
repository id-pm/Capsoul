using Capsoul.Models.Keyboard;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Windows;

namespace Capsoul.Services;

public static class KeyboardLayoutService
{
    private static readonly Dictionary<string, KeyboardLayout> _cache = new();

    private static readonly JsonSerializerOptions _options = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public static KeyboardLayout Load(string keyboardName)
    {
        if (string.IsNullOrWhiteSpace(keyboardName))
            throw new ArgumentException("Keyboard name cannot be null or empty.", nameof(keyboardName));

        if (_cache.TryGetValue(keyboardName, out var cached))
            return cached.Clone();


        string json = LoadJson(keyboardName);

        var layout = JsonSerializer.Deserialize<KeyboardLayout>(json, _options)
            ?? throw new InvalidOperationException(
                $"Failed to deserialize keyboard layout '{keyboardName}'.");

        layout.BuildVirtualKeyIndex();

        _cache[keyboardName] = layout;
        return layout;
    }

    private static string LoadJson(string keyboardName)
    {
        string filePath = Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory,
            "Keyboards",
            $"{keyboardName}.json"
        );

        if (File.Exists(filePath))
            return File.ReadAllText(filePath);

        var uri = new Uri($"Resources/{keyboardName}.json", UriKind.Relative);

        var resource = Application.GetResourceStream(uri)
            ?? throw new FileNotFoundException(
                $"Keyboard layout '{keyboardName}' not found " +
                $"neither in file system nor in WPF resources.");

        using var reader = new StreamReader(resource.Stream);
        return reader.ReadToEnd();
    }
}
