namespace MyGame.Abilities;

// Template Method: PickUp and Tick fix the order of the steps.
// Subclasses only fill in ApplyEffect and RemoveEffect.
public abstract class Ability
{
    public string Name { get; protected set; } = "";

    // How long the effect lasts after pickup (seconds)
    public float Duration { get; protected set; }

    // How long the ability stays on the map before disappearing (seconds)
    public float Lifetime { get; set; } = 10f;

    public bool Active { get; private set; }

    public float X { get; set; }
    public float Y { get; set; }

    // Template method: not virtual, so subclasses cannot change the steps
    public void PickUp(Player player)
    {
        Active = true;
        player.ActiveAbility = this;
        ApplyEffect(player);

        Console.WriteLine($"[Template] {Name} picked up by {player.Name} for {Duration} s");
    }

    // Template method: returns true on the tick the ability runs out
    public bool Tick(Player player, float seconds)
    {
        Duration -= seconds;

        if (Duration > 0)
            return false;

        RemoveEffect(player);
        Active = false;
        player.ActiveAbility = null;

        Console.WriteLine($"[Template] {Name} expired for {player.Name}");
        return true;
    }

    // Primitive operations: the only steps that differ between abilities
    protected abstract void ApplyEffect(Player player);

    protected abstract void RemoveEffect(Player player);
}
