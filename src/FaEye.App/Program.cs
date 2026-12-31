
using SDL3;
using FaEye.App.Sdl;

if (!SDL.Init(SDL.InitFlags.Video))
{
    Console.WriteLine(SDL.GetError());
    return;
}

try
{
    using var window = new SdlWindow(
        "FaEye SDL",
        400,
        300
    );
    window.Show();

    using var renderer = new SdlRenderer(window);

    bool running = true;

    while (running)
    {
        while (SDL.PollEvent(out var e))
        {
            if (e.Type == (uint)SDL.EventType.Quit)
                running = false;
        }

        renderer.Clear(0, 166, 147, 255);
        
        renderer.Present();

        SDL.Delay(16);
    }
}
finally
{
    SDL.Quit();
}
