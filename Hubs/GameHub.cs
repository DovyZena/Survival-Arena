namespace MyGame.Hubs;

using Microsoft.AspNetCore.SignalR;

public class GameHub : Hub
{
	private readonly GameState _gameState;
	private readonly Lobby _lobby;

	public GameHub(GameState gameState)
	{
		_gameState = gameState;
		_lobby = Lobby.GetInstance();
	}

	public Task<int> Join()
	{
		return _lobby.AddPlayerAsync(Context.ConnectionId);
	}

	public async Task SetName(string name)
	{
		var player = _lobby
			.GetPlayers()
			.FirstOrDefault(p =>
				p.ConnectionId == Context.ConnectionId);

		if (player == null)
			return;

		await _lobby.SetPlayerNameAsync(player.Id, name);
	}

	public async Task SetReady(bool ready)
	{
		var player = _lobby
			.GetPlayers()
			.FirstOrDefault(p =>
				p.ConnectionId == Context.ConnectionId);

		if (player == null)
			return;

		await _lobby.SetReadyAsync(player.Id, ready);
	}

	public Task SendInput(float vx, float vy)
	{
		_gameState.SetInput(Context.ConnectionId, vx, vy);

		return Task.CompletedTask;
	}

	public override async Task OnDisconnectedAsync(Exception? exception)
	{
		await _lobby.RemovePlayerAsync(Context.ConnectionId);

		_gameState.RemovePlayer(Context.ConnectionId);

		await base.OnDisconnectedAsync(exception);
	}
}
