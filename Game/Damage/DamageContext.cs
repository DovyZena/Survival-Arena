namespace MyGame.Damage;

public sealed class DamageContext
{
    public Player Player { get; }
    public int Amount { get; set; }
    public Enemy? Source { get; }
    public bool Blocked { get; set; }
    public string? Reason { get; set; }

    public DamageContext(Player player, int amount, Enemy? source = null)
    {
        Player = player;
        Amount = amount;
        Source = source;
    }
}