
using System;

namespace FaEye.App.Eye;

public sealed class EyeSdlSettings
{
    public string Title { get; set; } = "eye";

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
}
