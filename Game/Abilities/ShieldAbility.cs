namespace MyGame.Abilities;

public class ShieldAbility : Ability
{
    private readonly int hitsLeft = 1;

    public ShieldAbility()
    {
        Name = "Shield";
        Duration = 8f;
    }

    public override void Activate(Player player)
    {
        player.ShieldHits = hitsLeft;
    }

    public override void Deactivate(Player player)
    {
        player.ShieldHits = 0;
    }
}
