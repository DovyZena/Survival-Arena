public class Enemy : IEnemy, IPrototype
{
    // Mutable reference data makes shallow-versus-deep copy behavior observable.
    public sealed class MutableState
    {
        public int DebugValue { get; set; }

        public MutableState DeepClone() => new() { DebugValue = DebugValue };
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

    public Enemy(int x, int y, int speed)
    {
        X = x;
        Y = y;
        Speed = speed;
    }

    public virtual Enemy Clone() => DeepClone();
    public virtual Enemy ShallowClone()
    {
        var clone = (Enemy)MemberwiseClone();
        LogClone("Shallow", clone);
        return clone;
    }

    public virtual Enemy DeepClone()
    {
        Enemy clone = Type switch
        {
            "Bomb" => new Bomb((int)X, (int)Y, Speed, Width / 2, ((Bomb)this).TimeRemaining),
            "Rocket" => new Rocket((int)X, (int)Y, Speed, Width, Height),
            "Lazer" => new Lazer((int)X, (int)Y, Speed, Width, Height, "red"),
            "SpaceBomb" => new SpaceBomb((int)X, (int)Y, Speed, Width / 2, ((SpaceBomb)this).TimeRemaining),
            "SpaceRocket" => new SpaceRocket((int)X, (int)Y, Speed, Width, Height),
            "SpaceLazer" => new SpaceLazer((int)X, (int)Y, Speed, Width, Height, "red"),
            _ => new Enemy((int)X, (int)Y, Speed)
        };

        clone.X = X;
        clone.Y = Y;
        clone.HorizontalDirection = HorizontalDirection;
        clone.VerticalDirection = VerticalDirection;
        clone.SplitsOnWallHit = SplitsOnWallHit;
        clone.Color = Color;
        clone.State = State.DeepClone();
        LogClone("Deep", clone);
        return clone;
    }

    private void LogClone(string copyType, Enemy clone)
    {
        var sourceId = System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(this);
        var cloneId = System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(clone);
        var sourceStateId = System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(State);
        var cloneStateId = System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(clone.State);
        var originalValue = State.DebugValue;
        clone.State.DebugValue = originalValue + 1;
        var sourceValueAfterCloneChange = State.DebugValue;
        var cloneValueAfterChange = clone.State.DebugValue;
        clone.State.DebugValue = originalValue;

        Console.WriteLine(
            $"[Clone:{copyType}] {Type}: enemy identity source=0x{sourceId:X8}, clone=0x{cloneId:X8}; " +
            $"State identity source=0x{sourceStateId:X8}, clone=0x{cloneStateId:X8}, " +
            $"same State object={ReferenceEquals(State, clone.State)}. " +
            $"Changed clone State.DebugValue {originalValue}->{originalValue + 1}: " +
            $"source now sees {sourceValueAfterCloneChange}, clone sees {cloneValueAfterChange} (value restored).");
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
    }

    public void increaseSpeed()
    {
        Speed++;
    }
}
