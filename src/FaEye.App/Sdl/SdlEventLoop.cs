
using System;
using SDL3;

namespace FaEye.App.Sdl;

public sealed class SdlEventLoop
{
    public void Run(
        Action onFrame,
        Action<SDL.Event> onEvent)
    {
        ArgumentNullException.ThrowIfNull(onFrame);
        ArgumentNullException.ThrowIfNull(onEvent);

        if (!SDL.Init(SDL.InitFlags.Video))
        {
            Console.WriteLine(SDL.GetError());
            return;
        }
        
        if (!TTF.Init())
            throw new InvalidOperationException(SDL.GetError());

        bool running = true;

        while (running)
        {
            while (SDL.PollEvent(out var e))
            {
                if (e.Type == (uint)SDL.EventType.Quit)
                {
                    running = false;
                    break;
                }

                onEvent(e);
            }

            if (!running)
                break;

            onFrame();

            SDL.Delay(16);
        }
    }
}
