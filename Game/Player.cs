using MyGame.Abilities;

namespace MyGame;

public class Player
{
    public User User { get; set; } = new();

    // Player / Lobby information
    public int Id { get; set; }
    public string ConnectionId { get; set; } = "";
    public string Name
    {
        get => User.Name;
        set => User.Name = value;
    }
    public bool Ready { get; set; }

    // Position and movement
    public float X { get; set; }
    public float Y { get; set; }
    public float VX { get; set; }
    public float VY { get; set; }

    // Appearance
    public string Skin
    {
        get => User.EquippedSkin;
        set => User.EquippedSkin = value;
    }

    // Game statistics
    public int Health { get; set; } = 3;
    public int MaxHealth { get; set; } = 3;
    public int Coins
    {
        get => User.Coins;
        set => User.Coins = value;
    }
    public int Score { get; set; } = 0;

    // Movement
    public float Speed { get; set; } = 200f;

    // Abilities
    public Ability? ActiveAbility { get; set; }
    public int ShieldHits { get; set; }
    public bool CanPassWalls { get; set; }

    // Player operations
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
        if (ShieldHits > 0)
        {
            ShieldHits--;
            return;
        }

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

    public void EarnCoins(int amount) => User.EarnCoins(amount);

    public bool SpendCoins(int amount)
    {
        return User.SpendCoins(amount);
    }

    public void AddScore(int amount)
    {
        Score += amount;
    }
}
