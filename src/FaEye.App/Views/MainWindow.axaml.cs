using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Threading;

namespace FaEye.App.Controls;

public partial class FloatingCircle : UserControl
{
    // -------------------------
    // Settings
    // -------------------------

    public double NormalSize { get; set; } = 64;

    public double DimSize { get; set; } = 54;

    public double IconSize { get; set; } = 40;

    public double DimOpacity { get; set; } = 0.3;

    public double VisibleOpacity { get; set; } = 1;

    public double DimTime { get; set; } = 3;

    public double AnimationSpeed { get; set; } = 0.2;

    public IBrush CircleColor { get; set; } =
        new SolidColorBrush(Color.Parse("#66777777"));

    public string? IconPath { get; set; }


    // -------------------------
    // Internal state
    // -------------------------

    private double _currentSize;
    private double _targetSize;

    private bool _isPointerInside;

    private readonly DispatcherTimer _dimTimer;
    private readonly DispatcherTimer _animationTimer;


    // -------------------------
    // Constructor
    // -------------------------

    public FloatingCircle()
    {
        InitializeComponent();

        _currentSize = DimSize;
        _targetSize = DimSize;

        _dimTimer = new DispatcherTimer
        {
            Interval = TimeSpan.FromSeconds(DimTime)
        };

        _dimTimer.Tick += (_, _) =>
        {
            _dimTimer.Stop();

            if (!_isPointerInside)
                Dim();
        };

        _animationTimer = new DispatcherTimer
        {
            Interval = TimeSpan.FromMilliseconds(16)
        };

        _animationTimer.Tick += (_, _) => Animate();

        Circle.PointerEntered += OnPointerEntered;
        Circle.PointerExited += OnPointerExited;
        Circle.PointerPressed += OnPointerPressed;

        ApplySettings();
    }


    // -------------------------
    // Public behaviors
    // -------------------------

    public void Scale()
    {
        _dimTimer.Stop();

        Icon.Opacity = VisibleOpacity;

        _targetSize = NormalSize;

        _animationTimer.Start();
    }

    public void Reset()
    {
        _dimTimer.Stop();

        _targetSize = DimSize;

        _animationTimer.Start();
    }

    public void Dim()
    {
        if (_isPointerInside)
            return;

        Icon.Opacity = 0;

        Reset();
    }

    public void Show()
    {
        _dimTimer.Stop();

        Icon.Opacity = VisibleOpacity;

        _targetSize = NormalSize;

        _animationTimer.Start();
    }


    // -------------------------
    // Mouse behaviors
    // -------------------------

    private void OnPointerEntered(
        object? sender,
        PointerEventArgs e)
    {
        _isPointerInside = true;

        Show();
    }

    private void OnPointerExited(
        object? sender,
        PointerEventArgs e)
    {
        _isPointerInside = false;

        _dimTimer.Stop();
        _dimTimer.Start();
    }

    private void OnPointerPressed(
        object? sender,
        PointerPressedEventArgs e)
    {
        if (e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
        {
            Show();

            TopLevel.GetTopLevel(this)?.BeginMoveDrag(e);
        }
    }


    // -------------------------
    // Animation
    // -------------------------

    private void Animate()
    {
        double difference = _targetSize - _currentSize;

        if (Math.Abs(difference) < 0.5)
        {
            _currentSize = _targetSize;
            _animationTimer.Stop();
        }
        else
        {
            _currentSize += difference * AnimationSpeed;
        }

        Circle.Width = _currentSize;
        Circle.Height = _currentSize;

        Circle.CornerRadius = new CornerRadius(_currentSize / 2);
    }


    // -------------------------
    // Apply settings
    // -------------------------

    private void ApplySettings()
    {
        Circle.Background = CircleColor;

        Icon.Width = IconSize;
        Icon.Height = IconSize;

        if (!string.IsNullOrWhiteSpace(IconPath))
        {
            Icon.Source = new Avalonia.Media.Imaging.Bitmap(
                IconPath);
        }
    }
}