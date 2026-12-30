using System.Diagnostics;

/// <summary>
/// Temporary command-line benchmark comparing shared flyweights with allocating
/// one equivalent object per enemy. Run with: dotnet run -- --flyweight-benchmark [count]
/// </summary>
public static class FlyweightBenchmark
{
    private static readonly string[] EnemyTypes = ["Bomb", "Lazer", "Rocket"];

    public static void Run(int count)
    {
        RunShared(1000);
        RunPerEnemy(1000);

        Console.WriteLine($"Flyweight benchmark ({count:N0} enemy metadata lookups per run)");
        Console.WriteLine();

        Measure("Shared Flyweight", count, RunShared);
        Measure("One object per enemy", count, RunPerEnemy);
    }

    private static void Measure(string label, int count, Func<int, long> action)
    {
        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();

        var allocatedBefore = GC.GetAllocatedBytesForCurrentThread();
        var stopwatch = Stopwatch.StartNew();
        var checksum = action(count);
        stopwatch.Stop();
        var allocatedBytes = GC.GetAllocatedBytesForCurrentThread() - allocatedBefore;

        Console.WriteLine($"{label}:");
        Console.WriteLine($"  Time: {stopwatch.Elapsed.TotalMilliseconds:N2} ms");
        Console.WriteLine($"  Allocated: {allocatedBytes:N0} bytes ({allocatedBytes / (double)count:N2} bytes/lookup)");
    }

    private static long RunShared(int count)
    {
        long checksum = 0;
        for (var i = 0; i < count; i++)
        {
            var flyweight = EnemyFlyweightFactory.GetFlyweight(EnemyTypes[i % EnemyTypes.Length]);
            checksum += flyweight.ParticleCount + flyweight.EffectType.Length + flyweight.ParticleColor.Length;
        }
        return checksum;
    }

    private static long RunPerEnemy(int count)
    {
        long checksum = 0;
        for (var i = 0; i < count; i++)
        {
            EnemyFlyweight flyweight = (i % EnemyTypes.Length) switch
            {
                0 => (EnemyFlyweight)new BombEnemyFlyweight(),
                1 => new LaserEnemyFlyweight(),
                _ => new RocketEnemyFlyweight()
            };
            checksum += flyweight.ParticleCount + flyweight.EffectType.Length + flyweight.ParticleColor.Length;
        }
        return checksum;
    }
}
