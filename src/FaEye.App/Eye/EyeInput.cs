using System;
using SDL3;

namespace FaEye.App.Eye;

public sealed class EyeInput
{
    private bool _pressed;
    private bool _dragged;

    public bool IsHovered { get; private set; }

    public event Action? HoverStarted;
    public event Action? HoverEnded;
    public event Action? Clicked;
    public event Action? DragStarted;
    public event Action? Released;

    public void HandleEvent(SDL.Event e)
    {
        switch ((SDL.EventType)e.Type)
        {
            case SDL.EventType.WindowMouseEnter:
                IsHovered = true;
                HoverStarted?.Invoke();
                break;

            case SDL.EventType.WindowMouseLeave:
                IsHovered = false;
                HoverEnded?.Invoke();
                break;

            case SDL.EventType.MouseButtonDown:
                _pressed = true;
                _dragged = false;
                break;

            case SDL.EventType.MouseMotion:
                if (_pressed && !_dragged)
                {
                    _dragged = true;
                    DragStarted?.Invoke();
                }
                break;

            case SDL.EventType.MouseButtonUp:
                if (_pressed)
                {
                    if (!_dragged)
                        Clicked?.Invoke();

                    _pressed = false;
                    _dragged = false;
                    Released?.Invoke();
                }
                break;
        }
    }
}
