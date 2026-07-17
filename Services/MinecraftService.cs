namespace MinecraftHelper.Services;

/// <summary>
/// Provides Minecraft coordinate conversion logic.
/// </summary>
public sealed class MinecraftService
{
    public string ConvertToNether(double x, double z)
        => $"地獄座標\nX = {x / 8:0.##}\nZ = {z / 8:0.##}";

    public string ConvertToOverworld(double x, double z)
        => $"主世界座標\nX = {x * 8:0.##}\nZ = {z * 8:0.##}";

    public string CalculateStack(int total, int stackSize)
        => $"{total / stackSize} 組 {total % stackSize} 個";
}
