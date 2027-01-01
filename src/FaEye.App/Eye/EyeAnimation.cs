
using System;

namespace FaEye.App.Eye;

public sealed class EyeAnimation
{
    private double _startAngle;
    private double _targetAngle;
    private double _elapsed;

    private double _startOpacity = 1;
    private double _targetOpacity = 1;

    private double _opacityElapsed;

    public double Angle { get; private set; }

    public double Opacity { get; private set; } = 1;

    private double _rotationDuration = 350;
    private double _opacityDuration = 200;

    public void Rotate(double angle, double duration)
    {
        _startAngle = Angle;
        _targetAngle = Angle + angle;
        _elapsed = 0;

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
        _elapsed += deltaMilliseconds;

        double rotationProgress = Math.Clamp(
            _elapsed / _rotationDuration,
            0,
            1
        );

        double rotationEase = EaseOut(rotationProgress);

        Angle = _startAngle +
            (_targetAngle - _startAngle) * rotationEase;

        _opacityElapsed += deltaMilliseconds;

        double opacityProgress = Math.Clamp(
            _opacityElapsed / _opacityDuration,
            0,
            1
        );

        double opacityEase = EaseOut(opacityProgress);

        Opacity = _startOpacity +
            (_targetOpacity - _startOpacity) * opacityEase;
    }

    private static double EaseOut(double value)
    {
        return 1 - Math.Pow(1 - value, 3);
    }
}
