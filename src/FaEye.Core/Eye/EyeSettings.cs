
using System;

namespace FaEye.Core.Eye;

//This class represents the configuration of our floating circle.

public sealed class EyeSettings
{
    public double Size { get; set; } = 64;

    public double DimSize { get; set; } = 58;

    public double IconSize { get; set; } = 60;

    public string BackgroundColor { get; set; } = "#66777777";

    public double Opacity { get; set; } = 1.0;

    public double DimOpacity { get; set; } = 0.5;

    public double DimDelay { get; set; } = 3;

    public double AnimationDuration { get; set; } = 200;

    public string? IconPath { get; set; } = null;

    public double ClickRotationAngle { get; set; } = 360;

    public double ClickRotationDuration { get; set; } = 350;

    public void Validate()
    {
        if (Size <= 0)
            throw new ArgumentOutOfRangeException(nameof(Size));

        if (DimSize <= 0)
            throw new ArgumentOutOfRangeException(nameof(DimSize));

        if (IconSize <= 0)
            throw new ArgumentOutOfRangeException(nameof(IconSize));

        if (Opacity is < 0 or > 1)
            throw new ArgumentOutOfRangeException(nameof(Opacity));

        if (DimOpacity is < 0 or > 1)
            throw new ArgumentOutOfRangeException(nameof(DimOpacity));

        if (DimDelay < 0)
            throw new ArgumentOutOfRangeException(nameof(DimDelay));

        if (AnimationDuration <= 0)
            throw new ArgumentOutOfRangeException(nameof(AnimationDuration));

        if (ClickRotationAngle < -360)
            throw new ArgumentOutOfRangeException(nameof(ClickRotationAngle));

        if (ClickRotationDuration <= 0)
            throw new ArgumentOutOfRangeException(nameof(ClickRotationDuration));
    }
}
