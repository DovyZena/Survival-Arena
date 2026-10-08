namespace MyGame;

public interface IMovementStrategy
{
    void Move(Player player, float dx, float dy);
}
public class NormalMovement : IMovementStrategy
{
    public void Move(Player player, float dx, float dy)
    {
        double speed = player.Speed;
        player.VX = dx * player.Speed;
        player.VY = dy * player.Speed;
    }
}
public class IcyMovement : IMovementStrategy
{
    private double velocityX = 0f;
    private double velocityY = 0f;
    private float friction = 0.95f;

    public void Move(Player player, float dx, float dy)
    {
        // icy
    }
}
public class ReversedMovement : IMovementStrategy
{
    public void Move(Player player, float dx, float dy)
    {
        double speed = player.Speed;
        player.VX = -dx * player.Speed;
        player.VY = -dy * player.Speed;
    }
}
