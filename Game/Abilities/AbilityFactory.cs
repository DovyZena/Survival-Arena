namespace MyGame.Abilities;

// Factory: the only place that knows the concrete Ability classes
public class AbilityFactory
{
    public Ability CreateAbility(AbilityType type)
    {
        Ability ability = type switch
        {
            AbilityType.SpeedBoost => new SpeedBoostAbility(),
            AbilityType.Shield => new ShieldAbility(),
            AbilityType.Ghost => new GhostAbility(),
            _ => throw new ArgumentException($"Unknown ability type: {type}")
        };

        Console.WriteLine($"[AbilityFactory] {type} -> {ability.GetType().Name}");

        return ability;
    }
}
