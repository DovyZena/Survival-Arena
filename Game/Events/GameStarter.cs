using Microsoft.AspNetCore.SignalR;
using MyGame.Hubs;

namespace MyGame.Events;

public class GameStarter : ILobbyObserver
{
	private readonly Lobby _lobby;
	private readonly GameManager _manager;
	private readonly IHubContext<GameHub> _hub;

	public GameStarter(Lobby lobby, GameManager manager, IHubContext<GameHub> hub)
	{
		_lobby = lobby;
		_manager = manager;
		_hub = hub;
	}

	public async Task OnLobbyChangedAsync(LobbyChange change, IReadOnlyList<Player> players)
	{
		if (change != LobbyChange.ReadyChanged)
			return;

		if (!_lobby.IsReady())
			return;

		if (!_manager.StartGame())
			return;

		await _hub.Clients.All.SendAsync("GameStarted");
	}
}
