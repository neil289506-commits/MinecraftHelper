namespace MinecraftHelper.Models;

/// <summary>
/// Stores user preferences for the application.
/// </summary>
public sealed class AppSettings
{
    public string FontFamily { get; set; } = "Segoe UI";

    public double FontSize { get; set; } = 14;

    public double AnimationSpeed { get; set; } = 1.0;

    public double WindowOpacity { get; set; } = 0.96;

    public string Language { get; set; } = "中文";
}
