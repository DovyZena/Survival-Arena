public class Bomb : Enemy, IPrototype
{
    readonly double radius;
    public double TimeRemaining { get; private set; }
    public bool CanSpawnCopiesOnExplosion { get; set; } = true;

    public Bomb(int x, int y, int speed, double radius, double time) : base(x, y, speed)
    {
        Type = "Bomb";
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

    public new Bomb ShallowClone() => (Bomb)base.ShallowClone();
    public void ResetFuse(double time) => TimeRemaining = time;
    public override Bomb DeepClone()
    {
        var clone = new Bomb((int)X, (int)Y, Speed, radius, TimeRemaining)
        {
            CanSpawnCopiesOnExplosion = CanSpawnCopiesOnExplosion
        };
        CopyTo(clone);
        return clone;
    }
}
