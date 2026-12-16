namespace MyGame.Visitors;

// Job 1: build the data the browser needs to draw an enemy.
// Only bombs send their fuse time.
public class EnemySnapshotVisitor : IEnemyVisitor<GameState.EnemySnapshot>
{
    public GameState.EnemySnapshot VisitBomb(Bomb bomb) => Create(bomb, bomb.TimeRemaining);
    public GameState.EnemySnapshot VisitRocket(Rocket rocket) => Create(rocket, null);
    public GameState.EnemySnapshot VisitLazer(Lazer lazer) => Create(lazer, null);
    public GameState.EnemySnapshot VisitSpaceBomb(SpaceBomb bomb) => Create(bomb, bomb.TimeRemaining);
    public GameState.EnemySnapshot VisitSpaceRocket(SpaceRocket rocket) => Create(rocket, null);
    public GameState.EnemySnapshot VisitSpaceLazer(SpaceLazer lazer) => Create(lazer, null);

    private static GameState.EnemySnapshot Create(Enemy enemy, double? timeRemaining)
    {
        return new GameState.EnemySnapshot
        {
            Type = enemy.Type,
            Color = enemy.Color,
            X = enemy.X,
            Y = enemy.Y,
            Width = enemy.Width,
            Height = enemy.Height,
            TimeRemaining = timeRemaining
        };
    }
}
