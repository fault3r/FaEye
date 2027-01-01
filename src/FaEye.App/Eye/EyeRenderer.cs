
using System;
using System.IO;
using FaEye.App.Sdl;
using FaEye.Core;

namespace FaEye.App.Eye;

public sealed class EyeRenderer : IDisposable
{
    private readonly SdlRenderer _renderer;
    private readonly EyeAnimation _animation;
    private readonly EyeSettings _settings;

    public EyeRenderer(
        SdlRenderer renderer,
        EyeAnimation animation,
        EyeSettings settings)
    {
        ArgumentNullException.ThrowIfNull(renderer);
        ArgumentNullException.ThrowIfNull(animation);
        ArgumentNullException.ThrowIfNull(settings);

        _renderer = renderer;
        _animation = animation;
        _settings = settings;

        _renderer.LoadFont(_settings.FontPath, _settings.FontSize);

        if (!string.IsNullOrWhiteSpace(_settings.IconPath))
        {
            string iconPath = ResolveIconPath(_settings.IconPath);
            _renderer.LoadImage(iconPath);
        }
    }

    public void Render()
    {
        int radius = Math.Min(_settings.Width, _settings.Height) / 2 - 2;

        byte alpha = (byte)Math.Clamp(
            _settings.Alpha * _animation.Opacity, 0, 255);

        _renderer.DrawCircle(
            _settings.Width / 2,
            _settings.Height / 2,
            radius,
            _settings.Red,
            _settings.Green,
            _settings.Blue,
            alpha);

        if (_renderer.HasImage)
        {
            int iconSize = (int)Math.Min(
                _settings.IconSize,
                Math.Min(_settings.Width, _settings.Height));

            _renderer.DrawImage(
                _settings.Width / 2,
                _settings.Height / 2,
                iconSize,
                iconSize,
                _animation.Angle,
                alpha);
        }

        _renderer.Present();
    }

    private static string ResolveIconPath(string configuredPath)
    {
        if (Path.IsPathRooted(configuredPath))
            return configuredPath;

        string directPath = Path.GetFullPath(configuredPath);

        if (File.Exists(directPath))
            return directPath;

        string fileName = Path.GetFileName(configuredPath);

        string assetPath = Path.GetFullPath(
            Path.Combine("Assets", fileName));

        if (File.Exists(assetPath))
            return assetPath;

        return directPath;
    }

    public void Dispose() => _renderer.UnloadImage();
}
