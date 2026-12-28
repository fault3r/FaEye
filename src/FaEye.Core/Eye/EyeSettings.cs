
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

    public string? IconPath { get; set; }

    public double ClickRotationAngle { get; set; } = 360;

    public double ClickRotationDuration { get; set; } = 350;
}
