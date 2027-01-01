using System;
using System.IO;
using System.Text.Json;
using FaEye.Core;

namespace FaEye.Infrastructure.Settings;

public sealed class JsonSettingsStore
{
    private readonly string _filePath;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true
    };

    public JsonSettingsStore()
    {
        string directory = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "FaEye");

        _filePath = Path.Combine(directory, "settings.json");
    }

    public async Task<EyeSettings> LoadAsync(
        CancellationToken cancellationToken = default)
    {
        if (!File.Exists(_filePath))
            return new EyeSettings();

        try
        {
            string json = await File.ReadAllTextAsync(
                _filePath, cancellationToken).ConfigureAwait(false);

            EyeSettings settings =
                JsonSerializer.Deserialize<EyeSettings>(json, JsonOptions)
                ?? new EyeSettings();

            settings.Validate();
            return settings;
        }
        catch (JsonException)
        {
            return new EyeSettings();
        }
        catch (ArgumentOutOfRangeException)
        {
            return new EyeSettings();
        }
        catch (ArgumentException)
        {
            return new EyeSettings();
        }
    }

    public async Task SaveAsync(
        EyeSettings settings,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(settings);
        settings.Validate();

        string directory = Path.GetDirectoryName(_filePath)!;
        Directory.CreateDirectory(directory);

        string json = JsonSerializer.Serialize(settings, JsonOptions);
        string temporaryPath = _filePath + ".tmp";

        await File.WriteAllTextAsync(
            temporaryPath, json, cancellationToken).ConfigureAwait(false);

        File.Move(temporaryPath, _filePath, true);
    }
}
