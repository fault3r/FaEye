using System;

namespace FaEye.Core;

public sealed class EyeSettings
{
    // SDL window and drawing settings.
    public string Title { get; set; } = "FaEye";
    public int Width { get; set; } = 100;
    public int Height { get; set; } = 100;
    public byte Red { get; set; } = 0;
    public byte Green { get; set; } = 166;
    public byte Blue { get; set; } = 147;
    public byte Alpha { get; set; } = 255;
    public int FrameDelay { get; set; } = 16;
    public string FontPath { get; set; } =
        "/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf";
    public float FontSize { get; set; } = 10;

    // Eye behavior settings.
    public double Size { get; set; } = 64;
    public double DimSize { get; set; } = 58;
    public double IconSize { get; set; } = 62;
    public string? IconPath { get; set; } = "FaEye.App/Assets/fa-eye.png";
    public string BackgroundColor { get; set; } = "#66777777";
    public double Opacity { get; set; } = 1.0;
    public double DimOpacity { get; set; } = 0.7;
    public double DimDelay { get; set; } = 2;
    public double AnimationDuration { get; set; } = 350;
    public double ClickRotationAngle { get; set; } = 360;

    public void Validate()
    {
        if (string.IsNullOrWhiteSpace(Title))
            throw new ArgumentException("Window title cannot be empty.", nameof(Title));

        if (Width is <= 0 or >= 4096)
            throw new ArgumentOutOfRangeException(nameof(Width));

        if (Height is <= 0 or >= 4096)
            throw new ArgumentOutOfRangeException(nameof(Height));

        if (FrameDelay is < 1 or > 1000)
            throw new ArgumentOutOfRangeException(nameof(FrameDelay));

        if (FontSize is <= 0 or > 256)
            throw new ArgumentOutOfRangeException(nameof(FontSize));

        if (Size is <= 0 or >= 128)
            throw new ArgumentOutOfRangeException(nameof(Size));

        if (DimSize is <= 0 or >= 128)
            throw new ArgumentOutOfRangeException(nameof(DimSize));

        if (IconSize is <= 0 or >= 128)
            throw new ArgumentOutOfRangeException(nameof(IconSize));

        if (Opacity is < 0 or > 1)
            throw new ArgumentOutOfRangeException(nameof(Opacity));

        if (DimOpacity is < 0 or > 1)
            throw new ArgumentOutOfRangeException(nameof(DimOpacity));

        if (DimDelay is < 0 or > 1000)
            throw new ArgumentOutOfRangeException(nameof(DimDelay));

        if (AnimationDuration is < 0 or > 10000)
            throw new ArgumentOutOfRangeException(nameof(AnimationDuration));

        if (ClickRotationAngle is < -360 or > 360)
            throw new ArgumentOutOfRangeException(nameof(ClickRotationAngle));
    }
}
