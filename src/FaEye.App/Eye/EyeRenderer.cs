
using System;
using FaEye.App.Sdl;

namespace FaEye.App.Eye;

public sealed class EyeRenderer
{
    private readonly SdlRenderer _renderer;
    private readonly EyeAnimation _animation;
    private readonly EyeSdlSettings _settings;

    public EyeRenderer(
        SdlRenderer renderer,
        EyeAnimation animation,
        EyeSdlSettings settings)
    {
        ArgumentNullException.ThrowIfNull(renderer);
        ArgumentNullException.ThrowIfNull(animation);
        ArgumentNullException.ThrowIfNull(settings);

        _renderer = renderer;
        _animation = animation;
        _settings = settings;

        _renderer.LoadFont(
            _settings.FontPath,
            _settings.FontSize
        );
    }

    public void Render()
    {
        // _renderer.Clear();

        int radius = Math.Min(
            _settings.Width,
            _settings.Height
        ) / 2 - 2;

        byte alpha = (byte)Math.Clamp(
            _settings.Alpha * _animation.Opacity,
            0,
            255
        );

        _renderer.DrawCircle(
            _settings.Width / 2,
            _settings.Height / 2,
            radius,
            _settings.Red,
            _settings.Green,
            _settings.Blue,
            alpha
        );

        _renderer.DrawText(
            _settings.Title,
            _settings.Width / 2,
            _settings.Height / 2,
            _animation.Angle
        );

        _renderer.Present();
    }
}
