
using System;
using SDL3;

namespace FaEye.App.Sdl;

public sealed class SdlWindow : IDisposable
{
    public IntPtr Handler { get; }

    public SdlWindow(string title, int width, int height)
    {
        Handler = SDL.CreateWindow(
            title,
            width,
            height,
            SDL.WindowFlags.Transparent | SDL.WindowFlags.Borderless
        );

        if (Handler == IntPtr.Zero)
            throw new InvalidOperationException(SDL.GetError());
    }

    public void Show()
    {
        SDL.ShowWindow(Handler);
    }

    public void Dispose()
    {
        if (Handler != IntPtr.Zero)
            SDL.DestroyWindow(Handler);
    }
}
