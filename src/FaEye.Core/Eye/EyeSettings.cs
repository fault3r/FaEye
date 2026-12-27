
using System;

namespace FaEye.Core.Eye;

//This class represents the configuration of our floating circle.

public sealed class EyeSettings
{

    // Dimensions
    public double Size { get; set; } = 64;

    public double DimSize { get; set; } = 54;

    public double IconSize { get; set; } = 42;

    // Appearance
    public string BackgroundColor { get; set; } = "#66777777";

    public double VisibleOpacity { get; set; } = 1.0;

    public double DimOpacity { get; set; } = 0.3;

    // Behavior
    public double DimDelay { get; set; } = 3;

    public double AnimationDuration { get; set; } = 200;

    // Icon
    public string? IconPath { get; set; }
}
