namespace MyGame;

public class DefaultMapBuilder : IMapBuilder
{
    private const int WallCount = 25;
    private const int MinWallSize = 40;
    private const int MaxWallSize = 120;
    private const int WallSpacing = 40;
    private readonly IWallTheme wallTheme = new DefaultWallTheme();
    private Map? map;

    public void BuildMap(int width, int height)
    {
        map = new Map(width, height);
    }

    public void BuildWalls()
    {
        var map = GetMap();
        var random = new Random();

        var staticGroup = new WallGroup("StaticWalls");
        var movingGroup = new WallGroup("MovingWalls");
        map.AddWall(staticGroup);
        map.AddWall(movingGroup);

        staticGroup.Add(CreateLFormWall(550, 350, "L-Wall #1"));
        staticGroup.Add(CreateLFormWall(1550, 1250, "L-Wall #2"));

        var maxWidth = Math.Min(MaxWallSize, map.Width);
        var maxHeight = Math.Min(MaxWallSize, map.Height);
        var attempts = 0;

        while (map.Walls.Count < WallCount && attempts++ < WallCount * 100)
        {
            if (maxWidth < MinWallSize || maxHeight < MinWallSize)
                continue;

            var wallWidth = random.Next(MinWallSize, maxWidth + 1);
            var wallHeight = random.Next(MinWallSize, maxHeight + 1);

            var x = random.Next(0, map.Width - wallWidth + 1);
            var y = random.Next(0, map.Height - wallHeight + 1);

            bool isMoving = random.Next(0, 100) < 30; // 30% chance 
            Wall wall = isMoving
                ? new MovingWall(x, y, wallWidth, wallHeight, wallTheme)
                : new StaticWall(x, y, wallWidth, wallHeight, wallTheme);

            if (map.Walls.Any(existing => OverlapsWithSpacing(existing, wall)) ||
                OverlapsStartingPosition(wall))
                continue;

            if (isMoving)
                movingGroup.Add(wall);
            else
                staticGroup.Add(wall);
        }
        Console.WriteLine($"[WallGroup] DefaultMap: MapWalls -> StaticWalls ({staticGroup.Children.Count}), MovingWalls ({movingGroup.Children.Count})");

    }

    public Map GetMap() => map ?? throw new InvalidOperationException("BuildMap must be called before accessing the map.");

    private static bool OverlapsWithSpacing(Wall first, Wall second)
    {
        return first.X < second.X + second.Width + WallSpacing &&
               second.X < first.X + first.Width + WallSpacing &&
               first.Y < second.Y + second.Height + WallSpacing &&
               second.Y < first.Y + first.Height + WallSpacing;
    }

    private static bool OverlapsStartingPosition(Wall wall)
    {
        float[] startingXPositions = [300, 2100, 1200, 1650];

        return startingXPositions.Any(x =>
            x < wall.X + wall.Width && wall.X < x + 50 &&
            900 < wall.Y + wall.Height && wall.Y < 950);
    }
    private WallGroup CreateLFormWall(float x, float y, string name)
    {
        var group = new WallGroup(name);
        group.Add(new StaticWall(x, y, 140, 40, wallTheme));
        group.Add(new StaticWall(x, y + 40, 40, 100, wallTheme));
        group.SetTheme(new DefaultWallTheme());
        return group;
    }
}
