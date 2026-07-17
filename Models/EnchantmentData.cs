namespace MinecraftHelper.Models;

/// <summary>
/// Represents an enchantment entry available in the app.
/// </summary>
public sealed class EnchantmentData
{
    public string Name { get; set; } = string.Empty;

    public int MaxLevel { get; set; } = 1;

    public bool Conflicts { get; set; }

    public string ApplicableTools { get; set; } = string.Empty;

    public string AvailableOn { get; set; } = string.Empty;

    public string DisplayTitle => $"{Name} {MaxLevel}";

    public string Description => $"適用: {ApplicableTools} | 取得: {AvailableOn}";
}
