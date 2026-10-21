using Microsoft.Extensions.Hosting;
using Microsoft.AspNetCore.SignalR;
using System.Threading;
using System.Threading.Tasks;
using MyGame.Rendering;

namespace MyGame;

public class GameTicker : BackgroundService
{
    private readonly GameState _state;
    private readonly IHubContext<MyGame.Hubs.GameHub> _hub;
    private readonly IFrameRenderer _renderer;

    public GameTicker(GameState state, IHubContext<MyGame.Hubs.GameHub> hub, IFrameRenderer renderer)
    {
        _state = state;
        _hub = hub;
        _renderer = renderer;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var sw = System.Diagnostics.Stopwatch.StartNew();
        var last = sw.Elapsed;
        while (!stoppingToken.IsCancellationRequested)
        {
            var now = sw.Elapsed;
            var delta = (float)(now - last).TotalSeconds;
            last = now;
            _state.Tick(delta);
            var snap = _state.GetSnapshot();
            var frame = _renderer.RenderFrame(snap, _state.Width, _state.Height);
            await _hub.Clients.All.SendAsync("Frame", frame, cancellationToken: stoppingToken);
            await Task.Delay(33, stoppingToken);
        }
    }
}
