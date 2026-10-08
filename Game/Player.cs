namespace MyGame;

public class Player
{
    // Player / Lobby information
    public int Id { get; set; }
    public string ConnectionId { get; set; } = "";
    public string Name { get; set; } = "";
    public bool Ready { get; set; }

    // Position and movement
    public float X { get; set; }
    public float Y { get; set; }
    public float VX { get; set; }
    public float VY { get; set; }

    // Appearance
    public string Color { get; set; } = "Blue";

    // Game statistics
    public int Health { get; set; } = 100;
    public int MaxHealth { get; set; } = 100;
    public int Coins { get; set; } = 0;
    public int Score { get; set; } = 0;

    // Movement
    public float Speed { get; set; } = 200f;

    // Player operations
    //public void Move(float vx, float vy)
    //{
    //    VX = vx * Speed;
    //    VY = vy * Speed;
    //}
    public IMovementStrategy MovementStrategy { get; private set; } = new NormalMovement();

    public void SetMovementStrategy(IMovementStrategy strategy)
    {
        MovementStrategy = strategy;
    }
    public void Move(float X, float Y)
    {
        MovementStrategy.Move(this, X, Y);
    }

    public void TakeDamage(int amount)
    {
        Health -= amount;

        if (Health < 0)
            Health = 0;
    }

    public void Heal(int amount)
    {
        Health += amount;

        if (Health > MaxHealth)
            Health = MaxHealth;
    }

    public void EarnCoins(int amount)
    {
        Coins += amount;
    }

    public bool SpendCoins(int amount)
    {
        if (Coins < amount)
            return false;

        Coins -= amount;
        return true;
    }

    public void AddScore(int amount)
    {
        Score += amount;
    }
}