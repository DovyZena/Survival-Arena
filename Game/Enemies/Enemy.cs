public class Enemy : IEnemy, IPrototype
{
    public sealed class MutableState
    {
        public int DebugValue { get; set; }

        public MutableState Copy() => new() { DebugValue = DebugValue };
    }

    public float X { get; set; }
    public float Y { get; set; }
    public int Speed { get; set; }
    public string Type { get; protected set; } = "Enemy";
    public float Width { get; protected set; } = 24;
    public float Height { get; protected set; } = 24;
    public bool IsDestroyed { get; private set; }
    public float HorizontalDirection { get; set; }
    public float VerticalDirection { get; set; } = 1f;
    public bool SplitsOnWallHit { get; set; }
    public string Color { get; set; } = "Red";
    public MutableState State { get; private set; } = new();
    public EnemyFlyweight Flyweight => EnemyFlyweightFactory.GetFlyweight(Type);
    public float EffectTime { get; private set; }

    public Enemy(int x, int y, int speed)
    {
        X = x;
        Y = y;
        Speed = speed;
    }

    public virtual Enemy Clone()
    {
        var clone = new Enemy((int)X, (int)Y, Speed);
        CopyTo(clone);
        return clone;
    }

    protected void CopyTo(Enemy clone)
    {
        clone.X = X;
        clone.Y = Y;
        clone.HorizontalDirection = HorizontalDirection;
        clone.VerticalDirection = VerticalDirection;
        clone.EffectTime = EffectTime;
        clone.SplitsOnWallHit = SplitsOnWallHit;
        clone.Color = Color;
        clone.State = State.Copy();
    }

    public void Destroy()
    {
        IsDestroyed = true;
    }

    public void attack()
    {
        // Logic for the enemy to attack
    }

    public void move()
    {
        X += Speed * HorizontalDirection;
        Y += Speed * VerticalDirection;
    }

    public void Move(float seconds)
    {
        X += Speed * HorizontalDirection * seconds;
        Y += Speed * VerticalDirection * seconds;
    }

    public virtual void Update(float seconds)
    {
        Move(seconds);
        EffectTime += seconds;
    }

    protected void AdvanceEffect(float seconds) => EffectTime += seconds;

    public void increaseSpeed()
    {
        Speed++;
    }
}
