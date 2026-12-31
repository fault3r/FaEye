
using System;
using SDL3;

namespace FaEye.App.Sdl;

public sealed class SdlController
{
    private readonly SdlSettings _settings;

    public SdlController(SdlSettings settings)
    {
        if (!SDL.Init(SDL.InitFlags.Video))
            throw new InvalidOperationException(SDL.GetError());

        ArgumentNullException.ThrowIfNull(settings);

        _settings = settings;
    }

    public void Execute(
        Action? onTick = null)
    {
        try
        {
            using var window = new SdlWindow(
                _settings.Title,
                _settings.Width,
                _settings.Height
            );

            using var renderer = new SdlRenderer(
                window
            );

            window.Show();

            bool running = true;

            while (running)
            {
                while (SDL.PollEvent(out var e))
                {
                    if (e.Type == (uint)SDL.EventType.Quit)
                        running = false;
                }

                if (!running) break;

                onTick?.Invoke();

                SDL.Delay(16);
            }
        }
        finally
        {
            SDL.Quit();
        }
    }
}
