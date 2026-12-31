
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
            (SDL.WindowFlags)0
        );

        if (Handle == IntPtr.Zero)
            throw new InvalidOperationException(SDL.GetError());
    }

    public void Show()
    {
        SDL.ShowWindow(Handle);
    }

    public void Dispose()
    {
        SDL.DestroyWindow(Handle);
    }
}
