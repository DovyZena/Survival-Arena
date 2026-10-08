namespace MyGame.Abilities;

public abstract class Ability
{
    public string Name { get; protected set; } = "";

    // How long the effect lasts after pickup (seconds)
    public float Duration { get; set; }

    // How long the ability stays on the map before disappearing (seconds)
    public float Lifetime { get; set; } = 10f;

    public bool Active { get; set; }

    public float X { get; set; }
    public float Y { get; set; }

    public abstract void Activate(Player player);

    public abstract void Deactivate(Player player);
}
