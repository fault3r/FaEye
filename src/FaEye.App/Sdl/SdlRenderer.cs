using System;
using SDL3;

namespace FaEye.App.Sdl;

public sealed class SdlRenderer : IDisposable
{
    public IntPtr Handler { get; }

    private IntPtr _font;
    private IntPtr _imageTexture;

    public bool HasImage => _imageTexture != IntPtr.Zero;

    public SdlRenderer(SdlWindow window)
    {
        ArgumentNullException.ThrowIfNull(window);

        Handler = SDL.CreateRenderer(window.Handler, null);

        if (Handler == IntPtr.Zero)
            throw new InvalidOperationException(SDL.GetError());
    }

    public void LoadFont(string fontPath, float fontSize)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(fontPath);

        _font = TTF.OpenFont(fontPath, fontSize);

        if (_font == IntPtr.Zero)
            throw new InvalidOperationException(SDL.GetError());
    }

    public void LoadImage(string imagePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(imagePath);

        UnloadImage();

        IntPtr surface = SDL.LoadSurface(imagePath);

        if (surface == IntPtr.Zero)
            throw new InvalidOperationException(
                $"Could not load image '{imagePath}': {SDL.GetError()}");

        try
        {
            _imageTexture = SDL.CreateTextureFromSurface(Handler, surface);

            if (_imageTexture == IntPtr.Zero)
                throw new InvalidOperationException(SDL.GetError());
        }
        finally
        {
            SDL.DestroySurface(surface);
        }
    }
    public void UnloadImage()
    {
        if (_imageTexture == IntPtr.Zero)
            return;

        SDL.DestroyTexture(_imageTexture);
        _imageTexture = IntPtr.Zero;
    }

    public void Clear(
        byte red = 0,
        byte green = 0,
        byte blue = 0,
        byte alpha = 0)
    {
        SDL.SetRenderDrawColor(Handler, red, green, blue, alpha);
        SDL.RenderClear(Handler);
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
        SDL.SetRenderDrawColor(Handler, red, green, blue, alpha);

        for (int y = -radius; y <= radius; y++)
        {
            int x = (int)Math.Sqrt(radius * radius - y * y);

            SDL.RenderLine(
                Handler,
                centerX - x,
                centerY + y,
                centerX + x,
                centerY + y);
        }
    }

    public void DrawImage(
        int centerX,
        int centerY,
        int width,
        int height,
        double angle,
        byte alpha = 255)
    {
        if (_imageTexture == IntPtr.Zero)
            return;

        SDL.SetTextureAlphaMod(_imageTexture, alpha);

        var destination = new SDL.FRect
        {
            X = centerX - width / 2f,
            Y = centerY - height / 2f,
            W = width,
            H = height
        };

        SDL.RenderTextureRotated(
            Handler,
            _imageTexture,
            IntPtr.Zero,
            destination,
            angle,
            IntPtr.Zero,
            SDL.FlipMode.None);
    }

    public void DrawText(
        string text,
        int centerX,
        int centerY,
        byte red = 255,
        byte green = 255,
        byte blue = 255,
        byte alpha = 255)
    {
        if (_font == IntPtr.Zero)
            throw new InvalidOperationException("Font has not been loaded.");

        if (string.IsNullOrEmpty(text))
            return;

        var color = new SDL.Color
        {
            R = red,
            G = green,
            B = blue,
            A = alpha
        };

        IntPtr surface = TTF.RenderTextBlended(
            _font, text, UIntPtr.Zero, color);

        if (surface == IntPtr.Zero)
            throw new InvalidOperationException(SDL.GetError());

        try
        {
            IntPtr texture = SDL.CreateTextureFromSurface(Handler, surface);

            if (texture == IntPtr.Zero)
                throw new InvalidOperationException(SDL.GetError());

            try
            {
                SDL.GetTextureSize(
                    texture,
                    out float width,
                    out float height);

                var destination = new SDL.FRect
                {
                    X = centerX - width / 2,
                    Y = centerY - height / 2,
                    W = width,
                    H = height
                };

                SDL.RenderTexture(
                    Handler, texture, IntPtr.Zero, destination);
            }
            finally
            {
                SDL.DestroyTexture(texture);
            }
        }
        finally
        {
            SDL.DestroySurface(surface);
        }
    }

    public void Present()
    {
        SDL.RenderPresent(Handler);
    }

    public void Dispose()
    {
        UnloadImage();

        if (_font != IntPtr.Zero)
        {
            TTF.CloseFont(_font);
            _font = IntPtr.Zero;
        }

        if (Handler != IntPtr.Zero)
            SDL.DestroyRenderer(Handler);
    }
}
