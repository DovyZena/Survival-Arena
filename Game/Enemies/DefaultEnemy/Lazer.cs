using MyGame.Visitors;

public class Lazer : Enemy
{
    readonly double width;
    readonly double length;
    readonly string color;

    public Lazer(int x, int y, int speed, double width, double length, string color) : base(x, y, speed)
    {
        Type = "Lazer";
        Width = (float)Math.Max(4, width);
        Height = (float)Math.Max(20, length);
        this.width = width;
        this.length = length;
        this.color = color;
    }

    public override void Update(float seconds) => Move(seconds);

    public override Lazer Clone()
    {
        var clone = new Lazer((int)X, (int)Y, Speed, width, length, color);
        CopyTo(clone);
        return clone;
    }

    public override T Accept<T>(IEnemyVisitor<T> visitor) => visitor.VisitLazer(this);
}
