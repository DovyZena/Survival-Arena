using System.Diagnostics;

namespace MyGame;

public sealed class GameTimer
{
    private readonly Stopwatch _stopwatch = new();

    public void Start()
    {
        _stopwatch.Reset();
        _stopwatch.Start();
    }

    public void Stop() => _stopwatch.Stop();

    public TimeSpan Elapsed => _stopwatch.Elapsed;

    public string FormattedElapsed => $"{(int)_stopwatch.Elapsed.TotalMinutes:00}:{_stopwatch.Elapsed.Seconds:00}";
}
