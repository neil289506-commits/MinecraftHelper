namespace MinecraftHelper.Models;

/// <summary>
/// Represents a group of enchantments by category.
/// </summary>
public sealed class EnchantmentGroupData
{
    public string Category { get; set; } = string.Empty;

    public IReadOnlyList<EnchantmentData> Enchantments { get; set; } = Array.Empty<EnchantmentData>();
}
