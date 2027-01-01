using System;

namespace FaEye.App.Eye;

public sealed class EyeAnimation
{
    private double _startAngle;
    private double _targetAngle;
    private double _rotationElapsed;
    private double _rotationDuration = 350;

    private double _startOpacity = 1;
    private double _targetOpacity = 1;
    private double _opacityElapsed;
    private double _opacityDuration = 200;

    public double Angle { get; private set; }

    public double Opacity { get; private set; } = 1;

    public void Rotate(double angle, double duration)
    {
        _startAngle = Angle;
        _targetAngle = Angle + angle;
        _rotationElapsed = 0;
        _rotationDuration = Math.Max(1, duration);
    }

    public void SetOpacity(double opacity, double duration)
    {
        _startOpacity = Opacity;
        _targetOpacity = Math.Clamp(opacity, 0, 1);
        _opacityElapsed = 0;
        _opacityDuration = Math.Max(1, duration);
    }

    public void Update(double deltaMilliseconds)
    {
        _rotationElapsed += deltaMilliseconds;

        double rotationProgress = Math.Clamp(
            _rotationElapsed / _rotationDuration, 0, 1);

        Angle = _startAngle +
            (_targetAngle - _startAngle) * rotationProgress;

        _opacityElapsed += deltaMilliseconds;

        double opacityProgress = Math.Clamp(
            _opacityElapsed / _opacityDuration, 0, 1);

        Opacity = _startOpacity +
            (_targetOpacity - _startOpacity) * opacityProgress;
    }
}
