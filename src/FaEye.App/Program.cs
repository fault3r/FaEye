
using SDL3;
using FaEye.App.Sdl;
using FaEye.App.Eye;

var settings = new EyeSdlSettings();

if (!SDL.Init(SDL.InitFlags.Video))
    throw new InvalidOperationException(SDL.GetError());

try
{
    if (!TTF.Init())
        throw new InvalidOperationException(SDL.GetError());

    using var window = new SdlWindow(
        settings.Title,
        settings.Width,
        settings.Height
    );

    using var renderer = new SdlRenderer(window);

    var animation = new EyeAnimation();

    var eyeRenderer = new EyeRenderer(
        renderer,
        animation,
        settings
    );

    var eyeInput = new EyeInput();
    var eventLoop = new SdlEventLoop();

    eyeInput.HoverStarted += () =>
        animation.SetOpacity(1.0, 1000);

    eyeInput.HoverEnded += () =>
        animation.SetOpacity(0.2, 1000);

    eyeInput.Clicked += () =>
        animation.Rotate(360, 1000);

    window.Show();

    eventLoop.Run(
        onFrame: () =>
        {
            animation.Update(settings.FrameDelay);
            eyeRenderer.Render();
        },
        onEvent: eyeInput.HandleEvent
    );
}
finally
{
    TTF.Quit();
    SDL.Quit();
}