using Microsoft.Extensions.Hosting;
using Microsoft.AspNetCore.SignalR;
using System.Threading;
using System.Threading.Tasks;
using MyGame.Rendering;

namespace MyGame;

public class GameTicker : BackgroundService
{
    private readonly GameState _state;
    private readonly Lobby _lobby;
    private readonly GameManager _manager;
    private readonly IHubContext<MyGame.Hubs.GameHub> _hub;
    private readonly IFrameRenderer _renderer;
    private readonly HashSet<int> _notifiedDeadPlayers = new();
    private bool _gameOverCountdownStarted;
    private int _lastTimerSecond = -1;

    public GameTicker(GameState state, IHubContext<MyGame.Hubs.GameHub> hub, IFrameRenderer renderer)
    {
        _state = state;
        _lobby = Lobby.GetInstance();
        _manager = GameManager.GetInstance(_lobby, state);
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

            if (!_manager.IsRunning())
            {
                _gameOverCountdownStarted = false;
                _notifiedDeadPlayers.Clear();
                _lastTimerSecond = -1;
            }
            else
            {
                var elapsedSecond = (int)_manager.Timer.Elapsed.TotalSeconds;
                if (elapsedSecond != _lastTimerSecond)
                {
                    _lastTimerSecond = elapsedSecond;
                    await _hub.Clients.All.SendAsync("GameTimerUpdated", _manager.Timer.FormattedElapsed, cancellationToken: stoppingToken);
                }

                foreach (var player in snap.Players)
                {
                    if (player.Health <= 0 && _notifiedDeadPlayers.Add(player.Id))
                    {
                        if (_state.Players.TryGetValue(player.Id, out var deadPlayer))
                        {
                            deadPlayer.RecordSurvivalTime((int)_manager.Timer.Elapsed.TotalSeconds);
                        }
                        var survivalTime = _manager.Scoreboard?.GetScore(player.Id) ?? 0;
                        await _hub.Clients.All.SendAsync("PlayerDied", player.Id, survivalTime, cancellationToken: stoppingToken);
                        await _hub.Clients.All.SendAsync("LobbyPlayers", _lobby.GetPlayers(), cancellationToken: stoppingToken);
                    }
                }

                if (!_gameOverCountdownStarted && _state.AreAllPlayersDead())
                {
                    _gameOverCountdownStarted = true;
                    _ = ReturnToLobbyAfterDelayAsync(stoppingToken);
                }
            }

            var frame = _renderer.RenderFrame(snap, _state.Width, _state.Height);
            await _hub.Clients.All.SendAsync("Frame", frame, cancellationToken: stoppingToken);
            await Task.Delay(33, stoppingToken);
        }
    }

    private async Task ReturnToLobbyAfterDelayAsync(CancellationToken stoppingToken)
    {
        try
        {
            await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
            if (!_manager.IsRunning() || !_state.AreAllPlayersDead())
                return;

            _manager.EndGame();
            await _hub.Clients.All.SendAsync("LobbyPlayers", _lobby.GetPlayers(), cancellationToken: stoppingToken);
            await _hub.Clients.All.SendAsync("GameEnded", cancellationToken: stoppingToken);
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
        }
    }
}
