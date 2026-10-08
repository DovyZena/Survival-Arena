namespace MyGame.Abilities;

public class SpeedBoostAbility : Ability
{
    private readonly double speedMultiplier = 1.5;

    public SpeedBoostAbility()
    {
        Name = "Speed Boost";
        Duration = 5f;
    }

    public override void Activate(Player player)
    {
        player.Speed *= (float)speedMultiplier;

        // VX/VY were calculated with the old speed
        player.VX *= (float)speedMultiplier;
        player.VY *= (float)speedMultiplier;
    }

    public override void Deactivate(Player player)
    {
        player.Speed /= (float)speedMultiplier;
        player.VX /= (float)speedMultiplier;
        player.VY /= (float)speedMultiplier;
    }
}
