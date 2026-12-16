using MyGame.Visitors;

public class Rocket : Enemy
{
    readonly double width;
    readonly double height;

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

    public override Rocket Clone()
    {
        var clone = new Rocket((int)X, (int)Y, Speed, width, height);
        CopyTo(clone);
        return clone;
    }

    public override T Accept<T>(IEnemyVisitor<T> visitor) => visitor.VisitRocket(this);
}
