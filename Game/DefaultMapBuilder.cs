namespace MyGame;

public class DefaultMapBuilder : IMapBuilder
{
    private const int WallCount = 25;
    private const int MinWallSize = 40;
    private const int MaxWallSize = 120;
    private const int WallSpacing = 40;
    private Map? map;

    public void BuildMap(int width, int height)
    {
        map = new Map(width, height);
    }

    public void BuildWalls()
    {
        var map = GetMap();
        var random = new Random();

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
            var wall = new Wall(x, y, wallWidth, wallHeight);

            if (map.Walls.Any(existing => OverlapsWithSpacing(existing, wall)) ||
                OverlapsStartingPosition(wall))
                continue;

            map.AddWall(wall);
        }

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
}
