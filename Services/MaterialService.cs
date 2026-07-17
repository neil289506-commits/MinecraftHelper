using MinecraftHelper.Models;

namespace MinecraftHelper.Services;

/// <summary>
/// Calculates material requirements from a list of definitions.
/// </summary>
public sealed class MaterialService
{
    private readonly List<MaterialRequirementData> _materials =
    [
        new() { Name = "TNT", ItemId = "minecraft:tnt", Unit = "個", AmountPerUnit = 1 },
        new() { Name = "鐵軌", ItemId = "minecraft:rail", Unit = "個", AmountPerUnit = 1 },
        new() { Name = "火把", ItemId = "minecraft:torch", Unit = "個", AmountPerUnit = 1 },
        new() { Name = "混凝土", ItemId = "minecraft:concrete", Unit = "個", AmountPerUnit = 1 },
        new() { Name = "煙火", ItemId = "minecraft:firework_rocket", Unit = "個", AmountPerUnit = 1 },
        new() { Name = "火藥", ItemId = "minecraft:gunpowder", Unit = "個", AmountPerUnit = 1 }
    ];

    public IReadOnlyList<MaterialRequirementData> GetMaterials() => _materials;

    public Dictionary<string, int> Calculate(int quantity)
    {
        return _materials.ToDictionary(material => material.Name, material => quantity * material.AmountPerUnit);
    }
}
