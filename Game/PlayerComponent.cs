namespace MyGame;

public abstract class PlayerComponent
{
    public abstract int GetHealth();
    public abstract void TakeDamage(int amount);
    public abstract bool IsAlive();
}
