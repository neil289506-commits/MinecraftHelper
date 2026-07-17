namespace MinecraftHelper.Models;

/// <summary>
/// Represents a navigation item in the main sidebar.
/// </summary>
public sealed class NavigationItem
{
    public string Title { get; init; } = string.Empty;

    public string Icon { get; init; } = string.Empty;

    public string ViewModelKey { get; init; } = string.Empty;
}
