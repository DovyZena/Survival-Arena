using Microsoft.AspNetCore.SignalR;
using MyGame.Hubs;

namespace MyGame.Events;

public class GameStarter : ILobbyObserver
{
	private static readonly TimeSpan ReadyCountdown = TimeSpan.FromSeconds(5);
	private readonly object _countdownLock = new();
	private readonly Lobby _lobby;
	private readonly GameManager _manager;
	private readonly IHubContext<GameHub> _hub;
	private CancellationTokenSource? _countdown;

	public GameStarter(Lobby lobby, GameManager manager, IHubContext<GameHub> hub)
	{
		_lobby = lobby;
		_manager = manager;
		_hub = hub;
	}

	public Task OnLobbyChangedAsync(LobbyChange change, IReadOnlyList<Player> players)
	{
		lock (_countdownLock)
		{
			if (!_lobby.IsReady() || _lobby.StateName != nameof(ReadyState))
			{
				_countdown?.Cancel();
				_countdown = null;
				return Task.CompletedTask;
			}

			if (_countdown != null)
				return Task.CompletedTask;

			_countdown = new CancellationTokenSource();
			_ = StartAfterCountdownAsync(_countdown);
		}

		return Task.CompletedTask;
	}

	private async Task StartAfterCountdownAsync(CancellationTokenSource countdown)
	{
		try
		{
			await Task.Delay(ReadyCountdown, countdown.Token);

			lock (_countdownLock)
			{
				if (!ReferenceEquals(_countdown, countdown))
					return;

				_countdown = null;
				if (!_lobby.StartGame())
					return;

				if (!_manager.StartGame())
					return;
			}

			await _hub.Clients.All.SendAsync("GameStarted");
		}
		catch (OperationCanceledException)
		{
			// A player became unready or left during the countdown.
		}
		finally
		{
			countdown.Dispose();
		}
	}
}
