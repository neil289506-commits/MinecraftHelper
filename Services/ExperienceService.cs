namespace MinecraftHelper.Services;

/// <summary>
/// Provides XP calculations for Minecraft levels.
/// </summary>
public sealed class ExperienceService
{
    public int GetTotalXp(int level)
    {
        if (level <= 0) return 0;
        if (level <= 30) return level * 17;
        if (level <= 100) return 30 * 17 + (level - 30) * 37;
        return 30 * 17 + 70 * 37 + (level - 100) * 57;
    }

    public int GetLevelFromXp(int totalXp)
    {
        if (totalXp <= 0) return 0;
        if (totalXp <= 510) return (totalXp + 16) / 17;
        totalXp -= 510;
        if (totalXp <= 2590) return 30 + (totalXp + 36) / 37;
        totalXp -= 2590;
        return 100 + (totalXp + 56) / 57;
    }
}
