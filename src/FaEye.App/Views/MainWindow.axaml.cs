
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Threading;

namespace FaEye.App.Views;

public partial class MainWindow : Window
{
    private readonly DispatcherTimer _hideTimer;
    private readonly DispatcherTimer _animationTimer;

    private double _currentSize = 54;
    private double _targetSize = 54;

    private bool _isPointerInside;

    public MainWindow()
    {
        InitializeComponent();

        _hideTimer = new DispatcherTimer
        {
            Interval = TimeSpan.FromSeconds(2)
        };

        _hideTimer.Tick += (_, _) =>
        {
            _hideTimer.Stop();

            if (!_isPointerInside)
            {
                DockIcon.Opacity = 0;
                _targetSize = 54;
                _animationTimer.Start();
            }
        };

        _animationTimer = new DispatcherTimer
        {
            Interval = TimeSpan.FromMilliseconds(16)
        };

        _animationTimer.Tick += (_, _) => AnimateCircle();
    }

    private void OnPointerEntered(object? sender, PointerEventArgs e)
    {
        _isPointerInside = true;

        _hideTimer.Stop();

        DockIcon.Opacity = 1;

        _targetSize = 64;
        _animationTimer.Start();
    }

    private void OnPointerExited(object? sender, PointerEventArgs e)
    {
        _isPointerInside = false;

        _hideTimer.Stop();
        _hideTimer.Start();
    }

    private void AnimateCircle()
    {
        double difference = _targetSize - _currentSize;

        if (Math.Abs(difference) < 0.5)
        {
            _currentSize = _targetSize;
            _animationTimer.Stop();
        }
        else
        {
            _currentSize += difference * 0.2;
        }

        DockCircle.Width = _currentSize;
        DockCircle.Height = _currentSize;
        DockCircle.CornerRadius = new CornerRadius(_currentSize / 2);
    }

    private void OnPointerPressed(
        object? sender,
        PointerPressedEventArgs e)
    {
        if (e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
        {
            _hideTimer.Stop();
            _isPointerInside = true;

            DockIcon.Opacity = 1;
            _targetSize = 64;
            _animationTimer.Start();

            BeginMoveDrag(e);
        }
    }
}
