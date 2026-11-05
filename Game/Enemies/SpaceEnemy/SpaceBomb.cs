public class SpaceBomb : Enemy
{
    readonly double radius;
    public double TimeRemaining { get; private set; }
    public bool CanSpawnCopiesOnExplosion { get; set; } = true;

    public SpaceBomb(int x, int y, int speed, double radius, double time) : base(x, y, speed)
    {
        Type = "SpaceBomb";
        Width = Height = (float)Math.Max(12, radius * 2);
        this.radius = radius;
        TimeRemaining = time;
    }

    public override void Update(float seconds)
    {
        TimeRemaining -= seconds;
        if (TimeRemaining <= 0)
            Destroy();
    }

    public new SpaceBomb ShallowClone() => (SpaceBomb)base.ShallowClone();

    public void ResetFuse(double time) => TimeRemaining = time;

    public override SpaceBomb DeepClone()
    {
        var clone = new SpaceBomb((int)X, (int)Y, Speed, radius, TimeRemaining)
        {
            CanSpawnCopiesOnExplosion = CanSpawnCopiesOnExplosion
        };
        CopyTo(clone);
        return clone;
    }
}
