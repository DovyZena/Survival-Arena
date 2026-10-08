namespace MyGame.Abilities;

public class GhostAbility : Ability
{
    public GhostAbility()
    {
        Name = "Ghost";
        Duration = 4f;
    }

    public override void Activate(Player player)
    {
        player.CanPassWalls = true;
    }

    public override void Deactivate(Player player)
    {
        player.CanPassWalls = false;
    }
}
