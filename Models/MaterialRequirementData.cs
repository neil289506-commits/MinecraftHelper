namespace MinecraftHelper.Models;

/// <summary>
/// Represents a material entry used for requirement calculation.
/// </summary>
public sealed class MaterialRequirementData
{
    public string Name { get; set; } = string.Empty;

    public string ItemId { get; set; } = string.Empty;

    public string Unit { get; set; } = "個";

    public int AmountPerUnit { get; set; } = 1;

    public string DisplayText => string.IsNullOrWhiteSpace(ItemId)
        ? $"{Name} {AmountPerUnit}"
        : $"{ItemId} {AmountPerUnit}";
}
