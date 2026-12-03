using Microsoft.AspNetCore.SignalR;
using MyGame.Hubs;

namespace MyGame.Events;

public class GameStarter : ILobbyObserver
{
	private const int ReadyCountdownSeconds = 5;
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

	public async Task OnLobbyChangedAsync(LobbyChange change, IReadOnlyList<Player> players)
	{
		CancellationTokenSource? startedCountdown = null;
		var cancelledCountdown = false;

		lock (_countdownLock)
		{
			if (!_lobby.IsReady() || _lobby.StateName != nameof(ReadyState))
			{
				if (_countdown != null)
				{
					_countdown.Cancel();
					_countdown = null;
					cancelledCountdown = true;
				}
			}
			else if (_countdown == null)
			{
				_countdown = new CancellationTokenSource();
				startedCountdown = _countdown;
			}
		}

		if (startedCountdown != null)
		{
			await _hub.Clients.All.SendAsync("GameStarting");
			_ = StartAfterCountdownAsync(startedCountdown);
		}
		else if (cancelledCountdown)
			await _hub.Clients.All.SendAsync("GameStartCancelled");
	}

	private async Task StartAfterCountdownAsync(CancellationTokenSource countdown)
	{
		try
		{
			for (var secondsRemaining = ReadyCountdownSeconds; secondsRemaining > 0; secondsRemaining--)
			{
				await _hub.Clients.All.SendAsync(
					"GameStartingCountdown",
					secondsRemaining,
					cancellationToken: countdown.Token);
				await Task.Delay(TimeSpan.FromSeconds(1), countdown.Token);
			}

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
