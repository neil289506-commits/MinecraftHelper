using MinecraftHelper.Models;

namespace MinecraftHelper.Services;

/// <summary>
/// Provides enchantment reference data and formatting.
/// </summary>
public sealed class EnchantmentService
{
    public IReadOnlyList<EnchantmentGroupData> GetEnchantmentGroups()
    {
        return new List<EnchantmentGroupData>
        {
            new()
            {
                Category = "斧頭",
                Enchantments = new List<EnchantmentData>
                {
                    new() { Name = "效率", MaxLevel = 5, Conflicts = false, ApplicableTools = "斧頭/稿子/鏟/鍬", AvailableOn = "附魔台 / 鐵砧" },
                    new() { Name = "修補", MaxLevel = 1, Conflicts = false, ApplicableTools = "斧頭/劍/三叉戟/鏟/鍬", AvailableOn = "附魔台 / 鐵砧" },
                    new() { Name = "無盡修補", MaxLevel = 1, Conflicts = false, ApplicableTools = "斧頭/劍/三叉戟/鏟/鍬", AvailableOn = "附魔台 / 鐵砧" }
                }
            },
            new()
            {
                Category = "戰鬥型",
                Enchantments = new List<EnchantmentData>
                {
                    new() { Name = "鋒利", MaxLevel = 5, Conflicts = true, ApplicableTools = "劍/斧", AvailableOn = "附魔台 / 鐵砧" },
                    new() { Name = "火焰附加", MaxLevel = 2, Conflicts = false, ApplicableTools = "劍/弓", AvailableOn = "附魔台 / 鐵砧" },
                    new() { Name = "掠奪", MaxLevel = 3, Conflicts = false, ApplicableTools = "劍", AvailableOn = "附魔台 / 鐵砧" }
                }
            },
            new()
            {
                Category = "絲綢",
                Enchantments = new List<EnchantmentData>
                {
                    new() { Name = "絲綢之觸", MaxLevel = 1, Conflicts = false, ApplicableTools = "斧頭/稿子/鏟/鍬/劍", AvailableOn = "附魔台 / 鐵砧" }
                }
            },
            new()
            {
                Category = "工具型",
                Enchantments = new List<EnchantmentData>
                {
                    new() { Name = "效率", MaxLevel = 5, Conflicts = false, ApplicableTools = "斧頭/稿子/鏟/鍬", AvailableOn = "附魔台 / 鐵砧" },
                    new() { Name = "耐久", MaxLevel = 3, Conflicts = false, ApplicableTools = "斧頭/稿子/鏟/鍬/劍", AvailableOn = "附魔台 / 鐵砧" },
                    new() { Name = "修補", MaxLevel = 1, Conflicts = false, ApplicableTools = "斧頭/稿子/鏟/鍬/劍", AvailableOn = "附魔台 / 鐵砧" }
                }
            }
        };
    }
}
