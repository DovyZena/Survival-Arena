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
    private float velocityX = 0f;
    private float velocityY = 0f;
    private float friction = 0.95f;

    public void Move(Player player, float dx, float dy)
    {
        velocityX += dx * (float)player.Speed * 0.1f;
        velocityY += dy * (float)player.Speed * 0.1f;

        velocityX *= friction;
        velocityY *= friction;

        float maxSpeed = (float)player.Speed;
        velocityX = Math.Clamp(velocityX, -maxSpeed, maxSpeed);
        velocityY = Math.Clamp(velocityY, -maxSpeed, maxSpeed);

        player.VX = velocityX;
        player.VY = velocityY;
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
public class ConfusedMovement : IMovementStrategy
{
    private readonly Random _random = new Random();
    private DateTime _lastSwapTime = DateTime.UtcNow;
    private bool _isInverted = true;
    private readonly double _swapIntervalSeconds = 1.5; 

    public void Move(Player player, float dx, float dy)
    {
        if ((DateTime.UtcNow - _lastSwapTime).TotalSeconds >= _swapIntervalSeconds)
        {
            _isInverted = _random.Next(0, 2) == 0;
            _lastSwapTime = DateTime.UtcNow;
        }

        float speed = player.Speed;
        float factor = _isInverted ? -1f : 1f;

        player.VX = dx * speed * factor;
        player.VY = dy * speed * factor;
    }
}