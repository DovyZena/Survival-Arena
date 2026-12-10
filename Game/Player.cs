using MyGame.Abilities;
using MyGame.Damage;

namespace MyGame;

public class Player : PlayerComponent, GameColleague
{
    private GameMediator? _mediator;
    private readonly IDamageHandler _damagePipeline;
    internal PlayerGroup? SharedHealthGroup { get; set; }
    public User User { get; set; } = new();
    
    public Player()
    {
        var aliveCheck = new AliveCheckHandler();
        aliveCheck
            .SetNext(new GhostImmunityHandler())
            .SetNext(new ShieldAbsorbHandler())
            .SetNext(new HealthDamageHandler());
        _damagePipeline = aliveCheck;
    }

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
    public int Health { get; set; } = 1;
    public int MaxHealth { get; set; } = 1;
    public int Coins
    {
        get => User.Coins;
        set => User.Coins = value;
    }
    public int Score { get; set; } = 0;
    public int SurvivalTimeSeconds { get; private set; }
    public int PreviousSurvivalTimeSeconds { get; set; }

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

    public override int GetHealth() => SharedHealthGroup?.Health ?? Health;

    public override bool IsAlive() => GetHealth() > 0;

    public override void TakeDamage(int amount) => TakeDamage(amount, null);

    public DamageContext TakeDamage(int amount, Enemy? source)
    {
        var context = new DamageContext(this, amount, source);
        _damagePipeline.Handle(context);
        return context;
    }

    internal void ApplyRawDamage(int amount)
    {
        if (amount <= 0)
            return;

        if (SharedHealthGroup != null)
        {
            SharedHealthGroup.TakeDamage(amount);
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

    public void RecordSurvivalTime(int seconds)
    {
        SurvivalTimeSeconds = Math.Max(0, seconds);
        _mediator?.Notify(this, "PlayerDied");
    }

    public void SetMediator(GameMediator mediator) => _mediator = mediator;

    public GameMediator? GetMediator() => _mediator;
}
