namespace MyGame.Visitors;

// Job 3: is this enemy destroyed by a wall right now?
// Rockets fly through walls, a laser that splits is handled by the split logic in Map.
public class WallHitVisitor : IEnemyVisitor<bool>
{
    private readonly Map map;

    public WallHitVisitor(Map map)
    {
        this.map = map;
    }

    public bool VisitBomb(Bomb bomb) => TouchesWall(bomb);
    public bool VisitRocket(Rocket rocket) => false;
    public bool VisitLazer(Lazer lazer) => !lazer.SplitsOnWallHit && TouchesWall(lazer);
    public bool VisitSpaceBomb(SpaceBomb bomb) => TouchesWall(bomb);
    public bool VisitSpaceRocket(SpaceRocket rocket) => false;
    public bool VisitSpaceLazer(SpaceLazer lazer) => !lazer.SplitsOnWallHit && TouchesWall(lazer);

    private bool TouchesWall(Enemy enemy)
    {
        return map.IntersectsWall(enemy.X, enemy.Y, enemy.Width, enemy.Height);
    }
}
