using Microsoft.AspNetCore.SignalR;
using MyGame.Hubs;

namespace MyGame.Events;

public class LobbyBroadcaster : ILobbyObserver
{
	private readonly IHubContext<GameHub> _hub;

	public LobbyBroadcaster(IHubContext<GameHub> hub)
	{
		_hub = hub;
	}

	public Task OnLobbyChangedAsync(LobbyChange change, IReadOnlyList<Player> players)
	{
		return _hub.Clients.All.SendAsync("LobbyPlayers", players);
	}
}
