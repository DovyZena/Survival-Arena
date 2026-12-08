namespace MyGame.Abilities;

public sealed class GhostAbility : Ability
{
    public GhostAbility()
    {
        Name = "Ghost";
        Duration = 4f;
    }

    protected override void ApplyEffect(Player player)
    {
        player.CanPassWalls = true;
    }

    protected override void RemoveEffect(Player player)
    {
        player.CanPassWalls = false;
    }
}
