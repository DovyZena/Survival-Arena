namespace MyGame;

public interface IWallTheme
{
    string Color { get; }
    string TexturePath { get; }
    float GlowIntensity { get; }
}

public class DefaultWallTheme : IWallTheme
{
    public string Color { get; } = "Gray";
    public string TexturePath { get; } = "textures/wall_default.png";
    public float GlowIntensity => 0f;
}

public class SpaceWallTheme : IWallTheme
{
    public string Color { get; } = "NeonBlue";
    public string TexturePath { get; } = "textures/wall_space.png";
    public float GlowIntensity { get; } = 1.5f;
}