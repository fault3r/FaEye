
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

    public void DrawCircle(
       int centerX,
       int centerY,
       int radius,
       byte red,
       byte green,
       byte blue,
       byte alpha = 255)
    {
        SDL.SetRenderDrawColor(
            Handle,
            red,
            green,
            blue,
            alpha
        );

        for (int y = -radius; y <= radius; y++)
        {
            int x = (int)Math.Sqrt(radius * radius - y * y);

            SDL.RenderLine(
                Handle,
                centerX - x,
                centerY + y,
                centerY + y
            );
        }
        
        SDL.RenderPresent(Handle);
    }

    public void Dispose()
        => SDL.DestroyRenderer(Handle);
}
