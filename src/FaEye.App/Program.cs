using SDL3;
using FaEye.App.Sdl;
using FaEye.App.Eye;
using FaEye.Application;
using FaEye.Core;
using FaEye.Infrastructure.Settings;

var settingsStore = new JsonSettingsStore();
EyeSettings settings = await settingsStore.LoadAsync();
settings.Validate();

if (!SDL.Init(SDL.InitFlags.Video))
    throw new InvalidOperationException(SDL.GetError());

try
{
    if (!TTF.Init())
        throw new InvalidOperationException(SDL.GetError());

    using var window = new SdlWindow(
        settings.Title,
        settings.Width,
        settings.Height);

    using var renderer = new SdlRenderer(window);
    var animation = new EyeAnimation();
    using var eyeRenderer = new EyeRenderer(renderer, animation, settings);

    var eyeInput = new EyeInput();
    var eventLoop = new SdlEventLoop();
    using var application = new EyeApplication(settings);

    eyeInput.HoverStarted += () =>
    {
        application.Show();
        animation.SetOpacity(1.0, settings.AnimationDuration);
    };

    eyeInput.HoverEnded += () =>
    {
        application.ScheduleDim();
        animation.SetOpacity(0.2, settings.AnimationDuration);
    };

    eyeInput.Clicked += application.Click;
    application.ClickRotationRequested += angle =>
        animation.Rotate(angle, settings.AnimationDuration);

    eyeInput.DragStarted += application.Drag;
    eyeInput.Released += () =>
    {
        if (eyeInput.IsHovered)
            application.Show();
        else
            application.ScheduleDim();
    };

    window.Show();

    eventLoop.Run(
        onFrame: () =>
        {
            animation.Update(settings.FrameDelay);
            eyeRenderer.Render();
        },
        onEvent: eyeInput.HandleEvent);
}
finally
{
    try
    {
        await settingsStore.SaveAsync(settings);
    }
    finally
    {
        TTF.Quit();
        SDL.Quit();
    }
}
