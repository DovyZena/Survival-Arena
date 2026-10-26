public class SpaceRocket : Enemy
{
    double width;
    double height;

    public SpaceRocket(int x, int y, int speed, double width, double height) : base(x, y, speed)
    {
        Type = "SpaceRocket";
        Width = (float)Math.Max(12, width);
        Height = (float)Math.Max(12, height);
        this.width = width;
        this.height = height;
    }

    public override void Update(float seconds)
    {
        X += Speed * HorizontalDirection * seconds;
    }
}
