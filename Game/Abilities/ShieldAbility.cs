namespace MyGame.Abilities;

public sealed class ShieldAbility : Ability
{
    private readonly int hitsLeft = 1;

    public ShieldAbility()
    {
        Name = "Shield";
        Duration = 8f;
    }

    protected override void ApplyEffect(Player player)
    {
        player.ShieldHits = hitsLeft;
    }

    protected override void RemoveEffect(Player player)
    {
        player.ShieldHits = 0;
    }
}
