namespace MyGame;

public class SpaceMapBuilder : IMapBuilder
{
    private const int RoundWallCount = 60;
    private const int MinDiameter = 55;
    private const int MaxDiameter = 90;
    private const int WallSpacing = 30;

    private readonly IWallTheme wallTheme = new SpaceWallTheme();
    private Map? map;

    public void BuildMap(int width, int height)
    {
        map = new Map(width, height, useSpaceEnemies: true);
    }

    public void BuildWalls()
    {
        var map = GetMap();
        var width = map.Width;
        var height = map.Height;
        var maxDiameter = Math.Min(MaxDiameter, Math.Min(width, height));
        if (maxDiameter < MinDiameter)
            return;

        var random = new Random();
        var attempts = 0;

        while (map.Walls.Count < RoundWallCount && attempts++ < RoundWallCount * 200)
        {
            var diameter = random.Next(MinDiameter, maxDiameter + 1);
            var x = random.Next(0, width - diameter + 1);
            var y = random.Next(0, height - diameter + 1);

            bool isMoving = random.Next(0, 100) < 30;

            Wall wall = isMoving
                ? new MovingWall(x, y, diameter, diameter, wallTheme, isRound: true)
                : new StaticWall(x, y, diameter, diameter, wallTheme, isRound: true);

            if (map.Walls.Any(existing => OverlapsWithSpacing(existing, wall)) ||
                OverlapsStartingPosition(wall))
                continue;

            map.AddWall(wall);
        }
    }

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

    public Map GetMap() => map ?? throw new InvalidOperationException("BuildMap must be called before accessing the map.");
}
