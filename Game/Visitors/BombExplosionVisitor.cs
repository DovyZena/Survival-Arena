namespace MyGame.Visitors;

// Job 2: what an enemy leaves behind when it is destroyed.
// A bomb splits into 4 smaller bombs, other enemies leave nothing.
public class BombExplosionVisitor : IEnemyVisitor<List<Enemy>>
{
    private const float Offset = 100f;
    private const double FragmentFuse = 1.5;

    private static readonly (float X, float Y)[] Offsets =
    {
        (0f, -Offset),
        (Offset, 0f),
        (0f, Offset),
        (-Offset, 0f)
    };

    public List<Enemy> VisitBomb(Bomb bomb)
    {
        var fragments = new List<Enemy>();
        if (!bomb.CanSpawnCopiesOnExplosion)
            return fragments;

        foreach (var offset in Offsets)
        {
            var fragment = bomb.Clone();
            fragment.X += offset.X;
            fragment.Y += offset.Y;
            fragment.ResetFuse(FragmentFuse);
            fragment.CanSpawnCopiesOnExplosion = false;
            fragments.Add(fragment);
        }

        Log(bomb, fragments.Count);
        return fragments;
    }

    public List<Enemy> VisitSpaceBomb(SpaceBomb bomb)
    {
        var fragments = new List<Enemy>();
        if (!bomb.CanSpawnCopiesOnExplosion)
            return fragments;

        foreach (var offset in Offsets)
        {
            var fragment = bomb.Clone();
            fragment.X += offset.X;
            fragment.Y += offset.Y;
            fragment.ResetFuse(FragmentFuse);
            fragment.CanSpawnCopiesOnExplosion = false;
            fragments.Add(fragment);
        }

        Log(bomb, fragments.Count);
        return fragments;
    }

    public List<Enemy> VisitRocket(Rocket rocket) => new();
    public List<Enemy> VisitLazer(Lazer lazer) => new();
    public List<Enemy> VisitSpaceRocket(SpaceRocket rocket) => new();
    public List<Enemy> VisitSpaceLazer(SpaceLazer lazer) => new();

    private static void Log(Enemy bomb, int count)
    {
        Console.WriteLine($"[Visitor] BombExplosionVisitor.Visit{bomb.Type}: {bomb.Type} exploded into {count} fragments");
    }
}
