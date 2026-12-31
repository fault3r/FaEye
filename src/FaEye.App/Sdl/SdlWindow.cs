
using System;
using SDL3;

namespace FaEye.App.Sdl;

public sealed class SdlWindow : IDisposable
{
    public IntPtr Handle { get; }

    public SdlWindow(string title, int width, int height)
    {
        Handle = SDL.CreateWindow(
            title,
            width,
            height,
            flags: SDL.WindowFlags.AlwaysOnTop
                | SDL.WindowFlags.Transparent        
                | SDL.WindowFlags.Borderless
        );

        if (Handle == IntPtr.Zero)
            throw new InvalidOperationException(SDL.GetError());
    }

    public void Show()
        => SDL.ShowWindow(Handle);

    public void Dispose()
        => SDL.DestroyWindow(Handle);
}
