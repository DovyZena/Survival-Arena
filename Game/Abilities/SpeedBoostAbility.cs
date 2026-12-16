namespace MyGame.Abilities;

public sealed class SpeedBoostAbility : Ability
{
    private readonly double speedMultiplier = 1.5;

    public SpeedBoostAbility()
    {
        Name = "Speed Boost";
        Duration = 5f;
    }

    protected override void ApplyEffect(Player player)
    {
        player.Speed *= (float)speedMultiplier;

        // VX/VY were calculated with the old speed
        player.VX *= (float)speedMultiplier;
        player.VY *= (float)speedMultiplier;
    }

    protected override void RemoveEffect(Player player)
    {
        player.Speed /= (float)speedMultiplier;
        player.VX /= (float)speedMultiplier;
        player.VY /= (float)speedMultiplier;
    }
}
