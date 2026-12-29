
using System;
using System.IO;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using FaEye.Application.Abstractions;
using FaEye.Core.Eye;

namespace FaEye.Infrastructure.Settings;

public sealed class JsonSettingsStore : ISettingsStore
{
    private readonly string _filePath;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true
    };

    public JsonSettingsStore()
    {
        var directory = Path.Combine(
            Environment.GetFolderPath(
                Environment.SpecialFolder.ApplicationData),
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
            var json = await File.ReadAllTextAsync(
                _filePath,
                cancellationToken).ConfigureAwait(false);

            var settings = JsonSerializer.Deserialize<EyeSettings>(
                               json,
                               JsonOptions)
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
    }


    public async Task SaveAsync(
        EyeSettings settings,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(settings);

        settings.Validate();

        var directory = Path.GetDirectoryName(_filePath)!;

        Directory.CreateDirectory(directory);

        var json = JsonSerializer.Serialize(
            settings,
            JsonOptions);

        var temporaryPath = _filePath + ".tmp";

        await File.WriteAllTextAsync(
            temporaryPath,
            json,
            cancellationToken).ConfigureAwait(false);

        File.Move(temporaryPath, _filePath, true);
    }
}