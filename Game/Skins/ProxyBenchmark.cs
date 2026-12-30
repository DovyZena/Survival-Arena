using System.Diagnostics;
using MyGame;

/// <summary>
/// Temporary command-line benchmark for SkinProxy's lazy creation.
/// Run with: dotnet run -- --proxy-benchmark [count]
/// </summary>
public static class ProxyBenchmark
{
    private static readonly string[] SkinNames = ["Yellow", "Purple", "Black", "Crown", "Smile", "Star", "Heart", "Ghost"];

    public static void Run(int count)
    {
        // Warm both paths before collecting measurements.
        Measure("Warm-up", 1_000, CreateDirect);
        Measure("Warm-up", 1_000, CreateProxy);
        Measure("Warm-up", 1_000, CreateAndAccessDirect);
        Measure("Warm-up", 1_000, CreateAndAccessProxy);

        Console.WriteLine($"Proxy benchmark ({count:N0} skins per run)");
        Console.WriteLine("Creation-only shows lazy creation when skin properties are not used.");
        Console.WriteLine("Creation + access includes constructing the real Skin objects.");
        Console.WriteLine();

        Measure("Direct Skin: create only", count, CreateDirect);
        Measure("SkinProxy: create only", count, CreateProxy);
        Measure("Direct Skin: create + access", count, CreateAndAccessDirect);
        Measure("SkinProxy: create + access", count, CreateAndAccessProxy);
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

        if (label != "Warm-up")
        {
            Console.WriteLine($"{label}:");
            Console.WriteLine($"  Time: {stopwatch.Elapsed.TotalMilliseconds:N2} ms");
            Console.WriteLine($"  Allocated: {allocatedBytes:N0} bytes ({allocatedBytes / (double)count:N2} bytes/skin)");
        }
    }

    private static long CreateDirect(int count) => Create(count, useProxy: false, accessProperties: false);

    private static long CreateProxy(int count) => Create(count, useProxy: true, accessProperties: false);

    private static long CreateAndAccessDirect(int count) => Create(count, useProxy: false, accessProperties: true);

    private static long CreateAndAccessProxy(int count) => Create(count, useProxy: true, accessProperties: true);

    private static long Create(int count, bool useProxy, bool accessProperties)
    {
        ISkin[] skins = new ISkin[count];
        long checksum = 0;

        for (var i = 0; i < count; i++)
        {
            var name = SkinNames[i % SkinNames.Length];
            skins[i] = useProxy ? new SkinProxy(name) : new Skin(name);

            if (accessProperties)
            {
                checksum += skins[i].Name.Length
                    + skins[i].PreviewColor.Length
                    + skins[i].Shape.Length
                    + skins[i].Icon.Length;
            }
        }

        GC.KeepAlive(skins);
        return checksum;
    }
}
