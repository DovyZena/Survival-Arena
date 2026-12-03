using MyGame.Events;

namespace MyGame;

public class Lobby : GameColleague
{
	private static readonly Lobby instance = new Lobby();
	private static readonly string[] DefaultSkins = { "Red", "Blue", "Green", "Orange" };
	private readonly object _lock = new();

	private readonly Dictionary<int, Player> players = new();
	private readonly Dictionary<int, string> sessionTokens = new();
	private readonly List<ILobbyObserver> observers = new();

	private int nextPlayerId = 1;
	private MapType selectedMap = MapType.Default;
	private GameMode selectedGameMode = GameMode.FreeForAll;
	private ILobbyState state;
	private GameMediator? mediator;

	public int MaxPlayers { get; } = 4;

	public void SetMediator(GameMediator mediator)
	{
		lock (_lock)
		{
			this.mediator = mediator;
			foreach (var player in players.Values)
				player.SetMediator(mediator);
		}
	}

	public GameMediator? GetMediator() => mediator;

	public void SetPreviousGameStats(IEnumerable<Scoreboard.ScoreEntry> leaderboard)
	{
		var scores = leaderboard.ToDictionary(entry => entry.PlayerId, entry => entry.Score);
		lock (_lock)
		{
			foreach (var player in players.Values)
				player.PreviousSurvivalTimeSeconds = scores.GetValueOrDefault(player.Id);
		}
	}

	public MapType SelectedMap
	{
		get
		{
			lock (_lock)
				return selectedMap;
		}
	}
	private readonly ShopFacade _shopFacade;
	private Lobby()
	{
        _shopFacade = new ShopFacade(this);
		state = new WaitingForPlayersState(this);
    }

	public string StateName
	{
		get
		{
			lock (_lock)
				return state.Name;
		}
	}

	public GameMode SelectedGameMode
	{
		get
		{
			lock (_lock)
				return selectedGameMode;
		}
	}

	public bool StartGame()
	{
		lock (_lock)
			return state.StartGame();
	}

	internal void RefreshState()
	{
		if (!Monitor.IsEntered(_lock))
			throw new InvalidOperationException("Lobby lock is required.");
		if (AreAllPlayersReadyLocked())
			SetStateLocked(new ReadyState(this));
		else
			SetStateLocked(new WaitingForPlayersState(this));
	}

	internal void ReturnToWaitingState()
	{
		if (!Monitor.IsEntered(_lock))
			throw new InvalidOperationException("Lobby lock is required.");
		SetStateLocked(new WaitingForPlayersState(this));
	}

	private bool AreAllPlayersReadyLocked()
	{
		if (players.Count == 0)
			return false;

		foreach (var player in players.Values)
			if (!player.Ready)
				return false;

		return true;
	}

	private void SetStateLocked(ILobbyState newState)
	{
		if (state.GetType() == newState.GetType())
			return;

		var previousStateName = state.Name;
		state = newState;
		Console.WriteLine($"Lobby state changed: {previousStateName} -> {state.Name}");
	}

	internal bool TransitionToStarting()
	{
		if (!Monitor.IsEntered(_lock))
			throw new InvalidOperationException("Lobby lock is required.");

		if (state is not ReadyState || !AreAllPlayersReadyLocked())
			return false;

		SetStateLocked(new StartingState(this));
		return true;
	}

	internal bool StartGameFromState()
	{
		if (!Monitor.IsEntered(_lock))
			throw new InvalidOperationException("Lobby lock is required.");

		if (state is not StartingState || !AreAllPlayersReadyLocked())
			return false;

		SetStateLocked(new InGameState(this));
		return true;
	}

	public void EndGameState()
	{
		lock (_lock)
		{
			foreach (var player in players.Values)
				player.Ready = false;

			SetStateLocked(new WaitingForPlayersState(this));
		}
	}

	public Shop.ShopStatus OpenShop(int playerId) => _shopFacade.GetStatus(playerId);

    public static Lobby GetInstance()
	{
		return instance;
	}

	public void Attach(ILobbyObserver observer)
	{
		lock (_lock)
		{
			if (!observers.Contains(observer))
				observers.Add(observer);
		}
	}

	public void Detach(ILobbyObserver observer)
	{
		lock (_lock)
		{
			observers.Remove(observer);
		}
	}
 
	private async Task NotifyAsync(LobbyChange change)
	{
		ILobbyObserver[] current;
		List<Player> snapshot;

		lock (_lock)
		{
			current = observers.ToArray();
			snapshot = CopyPlayers();
		}

		foreach (var observer in current)
			await observer.OnLobbyChangedAsync(change, snapshot);
	}

	public async Task<int> AddPlayerAsync(string connectionId, string sessionToken)
	{
		int id;

		lock (_lock)
		{
			if (!state.CanJoin)
				return 0;

			var existing = players.Values
				.FirstOrDefault(p => p.ConnectionId == connectionId);

			if (existing != null)
				return existing.Id;

			var returningPlayer = sessionTokens
				.FirstOrDefault(entry => entry.Value == sessionToken);
			if (returningPlayer.Value != null && players.TryGetValue(returningPlayer.Key, out var returning))
			{
				returning.ConnectionId = connectionId;
				returning.Ready = false;
				id = returning.Id;
			}
			else
			{
				if (players.Count >= MaxPlayers)
					return 0;

				id = nextPlayerId++;
				var defaultSkin = DefaultSkins.First(skin =>
					players.Values.All(player => !player.User.OwnsSkin(skin)));

				players[id] = new Player
				{
					Id = id,
					ConnectionId = connectionId,
					User = new User
					{
						Name = $"Player {id}",
						Coins = 100,
						Skins = new List<string> { defaultSkin },
						EquippedSkin = defaultSkin
					},
					Ready = false,
				};
				if (mediator != null)
					players[id].SetMediator(mediator);
				sessionTokens[id] = sessionToken;
			}
			state.AddUser();
		}

		await NotifyAsync(LobbyChange.PlayerJoined);

		return id;
	}

	public async Task SetPlayerNameAsync(int playerId, string name)
	{
		lock (_lock)
		{
			if (!players.TryGetValue(playerId, out var player))
				return;

			player.Name = name;
		}

		await NotifyAsync(LobbyChange.PlayerRenamed);
	}

	public async Task<bool> SetReadyAsync(int playerId, bool ready)
	{
		lock (_lock)
		{
			if (!state.CanChangeReady)
				return false;

			if (!players.TryGetValue(playerId, out var player))
				return false;

			player.Ready = ready;
			state.ReadyChanged();
		}

		await NotifyAsync(LobbyChange.ReadyChanged);
		return true;
	}

	public async Task<bool> RemovePlayerAsync(string connectionId)
	{
		lock (_lock)
		{
			var player = players.Values
				.FirstOrDefault(p => p.ConnectionId == connectionId);

			if (player == null)
				return false;

			players.Remove(player.Id);
			sessionTokens.Remove(player.Id);
			state.RemoveUser();
		}

		await NotifyAsync(LobbyChange.PlayerLeft);

		return true;
	}

	public bool IsFull()
	{
		lock (_lock)
		{
			return players.Count >= MaxPlayers;
		}
	}

	public void SetMapChoice(MapType mapType)
	{
		lock (_lock)
			selectedMap = mapType;
	}

	public void SetGameModeChoice(GameMode gameMode)
	{
		lock (_lock)
			selectedGameMode = gameMode;
	}

	public bool IsReady()
	{
		lock (_lock)
			return AreAllPlayersReadyLocked();
	}

	public List<Player> GetPlayers()
	{
		lock (_lock)
		{
			return CopyPlayers();
		}
	}

	private List<Player> CopyPlayers()
	{
		return players.Values
			.Select(p => new Player
			{
				Id = p.Id,
				ConnectionId = p.ConnectionId,
				User = p.User,
				Ready = p.Ready,
				PreviousSurvivalTimeSeconds = p.PreviousSurvivalTimeSeconds,
			})
			.ToList();
	}

	public bool ExecutePlayerCommand(int playerId, Func<Player, bool> execute)
	{
		lock (_lock)
		{
			if (!players.TryGetValue(playerId, out var player))
				return false;
			return execute(player);
		}
	}

	public void Clear()
	{
		lock (_lock)
		{
			players.Clear();
			sessionTokens.Clear();
			nextPlayerId = 1;
			selectedMap = MapType.Default;
			selectedGameMode = GameMode.FreeForAll;
			SetStateLocked(new WaitingForPlayersState(this));
		}
	}
}
