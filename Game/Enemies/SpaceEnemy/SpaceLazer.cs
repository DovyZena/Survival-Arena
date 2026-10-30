public class SpaceLazer : Enemy
{
    double width;
    double length;
    string color;

    public SpaceLazer(int x, int y, int speed, double width, double length, string color) : base(x, y, speed)
    {
        Type = "SpaceLazer";
        Width = (float)Math.Max(4, width);
        Height = (float)Math.Max(20, length);
        this.width = width;
        this.length = length;
        this.color = color;
    }

    public override void Update(float seconds) => Move(seconds);
}
