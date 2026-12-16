using MyGame.Visitors;

public class SpaceRocket : Enemy
{
    readonly double width;
    readonly double height;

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

    public override SpaceRocket Clone()
    {
        var clone = new SpaceRocket((int)X, (int)Y, Speed, width, height);
        CopyTo(clone);
        return clone;
    }

    public override T Accept<T>(IEnemyVisitor<T> visitor) => visitor.VisitSpaceRocket(this);
}
