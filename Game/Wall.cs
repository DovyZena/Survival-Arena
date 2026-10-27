namespace MyGame;

public abstract class Wall
{
    public float X { get; set; }
    public float Y { get; set; }
    public float Width { get; }
    public float Height { get; }
    public bool IsRound { get; }
    
    public IWallTheme Theme { get; set; }

    public Wall(float x, float y, float width, float height, IWallTheme theme, bool isRound = false)
    {
        X = x;
        Y = y;
        Width = width;
        Height = height;
        IsRound = isRound;
        Theme = theme;
    }
    public virtual void Update(float seconds)
    {
    }
}

public class StaticWall : Wall
{
    public StaticWall(float x, float y, float width, float height, IWallTheme theme, bool isRound = false)
        : base(x, y, width, height, theme, isRound)
    {
    }
}

public class MovingWall : Wall
{
    private static int _nextId;
    private readonly int _id = ++_nextId;

    private readonly float startX;
    private readonly float startY;

    private float timer = 0f;
    private bool isMovingToTarget = true;

    public float ShiftDistance { get; set; } = 100f;   
    public float MoveDuration { get; set; } = 1.0f;    
    public float PauseDuration { get; set; } = 3.0f; 
    public string Direction { get; set; } = "Horizontal";

    public MovingWall(float x, float y, float width, float height, IWallTheme theme, bool isRound = false)
        : base(x, y, width, height, theme, isRound)
    {
        startX = x;
        startY = y;
    }

    public override void Update(float seconds)
    {
        timer += seconds;

        float cycleDuration = MoveDuration + PauseDuration;

        if (timer >= cycleDuration)
        {
            timer -= cycleDuration;
            isMovingToTarget = !isMovingToTarget;

            Console.WriteLine($"[MovingWall #{_id}] {(isMovingToTarget ? "starts moving to target" : "starts returning to start")} " +
                              $"({Direction}) at X={X:F0}, Y={Y:F0}");
        }

        float progress = Math.Clamp(timer / MoveDuration, 0f, 1f);

        float currentFactor = isMovingToTarget ? progress : (1f - progress);
        float currentOffset = ShiftDistance * currentFactor;

        if (Direction == "Horizontal")
        {
            X = startX + currentOffset;
        }
        else
        {
            Y = startY + currentOffset;
        }
    }
}