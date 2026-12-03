namespace MyGame.Hubs;

using Microsoft.AspNetCore.SignalR;

public class GameHub : Hub
{
	private readonly GameState _gameState;
	private readonly Lobby _lobby;
	private readonly ShopFacade _shopFacade;
	private readonly ShopMenu _shopMenu;

	public GameHub(GameState gameState)
	{
		_gameState = gameState;
		_lobby = Lobby.GetInstance();
		_shopMenu = new ShopMenu(new ShopFacade(_lobby));
	}

	public async Task<int> Join(string sessionToken)
	{
		if (string.IsNullOrWhiteSpace(sessionToken) || sessionToken.Length > 100)
			return 0;

		return await _lobby.AddPlayerAsync(Context.ConnectionId, sessionToken);
	}

	public async Task SetName(string name)
	{
		var player = GetCurrentPlayer();

		if (player == null)
			return;

		await _lobby.SetPlayerNameAsync(player.Id, name);
	}

	public async Task<bool> SetReady(bool ready)
	{
		var player = GetCurrentPlayer();

		if (player == null)
			return false;

		return await _lobby.SetReadyAsync(player.Id, ready);
	}

	public string GetMapChoice() => _lobby.SelectedMap.ToString();

	public async Task<bool> SetMapChoice(string mapChoice)
	{
		if (GetCurrentPlayer() == null ||
			!Enum.TryParse<MapType>(mapChoice, ignoreCase: true, out var selectedMap) ||
			!Enum.IsDefined(selectedMap))
			return false;

		_lobby.SetMapChoice(selectedMap);
		await Clients.All.SendAsync("MapChoiceChanged", selectedMap.ToString());
		return true;
	}

	public string GetGameModeChoice() => _lobby.SelectedGameMode.ToString();

	public async Task<bool> SetGameModeChoice(string gameModeChoice)
	{
		if (GetCurrentPlayer() == null ||
			!Enum.TryParse<GameMode>(gameModeChoice, ignoreCase: true, out var selectedMode) ||
			!Enum.IsDefined(selectedMode))
			return false;

		_lobby.SetGameModeChoice(selectedMode);
		await Clients.All.SendAsync("GameModeChoiceChanged", selectedMode.ToString());
		return true;
	}

	public Shop.ShopStatus GetShopStatus()
	{
		var player = GetCurrentPlayer();
		return player == null ? new Shop.ShopStatus() : _shopMenu.Show(player.Id);
	}

	public async Task<Shop.ShopStatus> BuySkin(string skin)
	{
		var player = GetCurrentPlayer();
		if (player != null)
			_shopMenu.OnBuyClicked(player.Id, skin);

		await Clients.All.SendAsync("LobbyPlayers", _lobby.GetPlayers());
		return GetShopStatus();
	}

	public Shop.ShopStatus EquipSkin(string skin)
	{
		var player = GetCurrentPlayer();
		if (player != null)
			_shopMenu.OnEquipClicked(player.Id, skin);
		return GetShopStatus();
	}

	public async Task<bool> UndoShopAction()
	{
		var player = GetCurrentPlayer();
		if (player == null || !_shopMenu.OnUndoClicked(player.Id))
			return false;

		await Clients.All.SendAsync("LobbyPlayers", _lobby.GetPlayers());
		return true;
	}

	public object GetScoreboard()
	{
		var player = GetCurrentPlayer();
		var scoreboard = GameManager.GetInstance(_lobby, _gameState).Scoreboard;
		return new
		{
			survivalTimeSeconds = player == null || scoreboard == null ? 0 : scoreboard.GetScore(player.Id),
			leaderboard = scoreboard?.GetLeaderboard() ?? new List<Scoreboard.ScoreEntry>()
		};
	}

	private Player? GetCurrentPlayer() => _lobby.GetPlayers()
		.FirstOrDefault(p => p.ConnectionId == Context.ConnectionId);

	public Task SendInput(float vx, float vy)
	{
		_gameState.SetInput(Context.ConnectionId, vx, vy);

		return Task.CompletedTask;
	}

	public override async Task OnDisconnectedAsync(Exception? exception)
	{
		var disconnectedConnectionId = Context.ConnectionId;
		await Task.Delay(TimeSpan.FromSeconds(30));

		await _lobby.RemovePlayerAsync(disconnectedConnectionId);
		_gameState.RemovePlayer(disconnectedConnectionId);

		await base.OnDisconnectedAsync(exception);
	}
}
