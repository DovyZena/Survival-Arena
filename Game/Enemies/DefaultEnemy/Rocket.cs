public class Rocket : Enemy
{
    double width;
    double height;

    public Rocket(int x, int y, int speed, double width, double height) : base(x, y, speed)
    {
        Type = "Rocket";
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
