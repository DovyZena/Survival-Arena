namespace MyGame;

public class Wall
{
    public float X { get; }
    public float Y { get; }
    public float Width { get; }
    public float Height { get; }
    public bool IsRound { get; }

    public Wall(float x, float y, float width, float height, bool isRound = false)
    {
        X = x;
        Y = y;
        Width = width;
        Height = height;
        IsRound = isRound;
    }
}
