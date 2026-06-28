namespace CodexMeter.Models;

/// <summary>
/// Visual style used for the usage gauge display.
/// </summary>
public enum MeterStyle
{
    Circular,
    Horizontal,
    Battery
}

/// <summary>
/// Extension helpers for <see cref="MeterStyle"/>.
/// </summary>
public static class MeterStyleExtensions
{
    /// <summary>
    /// Returns a human-readable title for the meter style.
    /// </summary>
    public static string GetTitle(this MeterStyle style) => style switch
    {
        MeterStyle.Circular   => "Circular",
        MeterStyle.Horizontal => "Horizontal",
        MeterStyle.Battery    => "Battery",
        _                     => style.ToString()
    };
}
