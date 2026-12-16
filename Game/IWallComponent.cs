namespace MyGame;

public interface IWallComponent
{
    void Update(float seconds);
    bool Intersects(float x, float y, float width, float height);
    void SetTheme(IWallTheme theme);
    List<Wall> GetWalls();
}