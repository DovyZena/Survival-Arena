public class Enemy : IEnemy, IPrototype
{
    public float X { get; set; }
    public float Y { get; set; }
    public int Speed { get; set; }
    public string Type { get; protected set; } = "Enemy";
    public float Width { get; protected set; } = 24;
    public float Height { get; protected set; } = 24;
    public bool IsDestroyed { get; private set; }
    public float HorizontalDirection { get; set; }

    public Enemy(int x, int y, int speed)
    {
        X = x;
        Y = y;
        Speed = speed;
    }

    public virtual Enemy Clone()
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
        clone.IsDestroyed = IsDestroyed;
        return clone;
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
        Y += Speed;
    }

    public void Move(float seconds)
    {
        Y += Speed * seconds;
    }

    public virtual void Update(float seconds)
    {
        Move(seconds);
    }

    public void increaseSpeed()
    {
        Speed = Math.Min(Speed + 1, 100);
    }
}
