
using System;
using SDL3;

namespace FaEye.App.Sdl;

public sealed class SdlRenderer : IDisposable
{
    public IntPtr Handle { get; }

    public SdlRenderer(SdlWindow window)
    {
        ArgumentNullException.ThrowIfNull(window);

        Handle = SDL.CreateRenderer(window.Handle, null);

        if (Handle == IntPtr.Zero)
            throw new InvalidOperationException(SDL.GetError());
    }

    public void Clear(byte red, byte green, byte blue, byte alpha = 255)
    {
        SDL.SetRenderDrawColor(
            Handle,
            red,
            green,
            blue,
            alpha
        );

        SDL.RenderClear(Handle);
    }

    public void Present()
    {
        SDL.RenderPresent(Handle);
    }

    public void Dispose()
    {
        SDL.DestroyRenderer(Handle);
    }
}
