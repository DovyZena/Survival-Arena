using MyGame.Events;

namespace MyGame;

public class Lobby
{
	private static readonly Lobby instance = new Lobby();
	private static readonly string[] DefaultSkins = { "Red", "Blue", "Green", "Orange" };
	private readonly object _lock = new();

	private readonly Dictionary<int, Player> players = new();
	private readonly Dictionary<int, string> sessionTokens = new();
	private readonly List<ILobbyObserver> observers = new();

	private int nextPlayerId = 1;
	private MapType selectedMap = MapType.Default;
	private ILobbyState state;

	public int MaxPlayers { get; } = 4;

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

	public string StateName { get { lock (_lock) return state.Name; } }

	public bool StartGame() { lock (_lock) return state.StartGame(); }

	public void RefreshState()
	{
		lock (_lock) RefreshStateLocked();
	}

	private void RefreshStateLocked()
	{
		if (state is InGameState) return;
		if (state is StartingState && AreAllPlayersReadyLocked()) return;
		SetStateLocked(AreAllPlayersReadyLocked()
			? new ReadyState(this) : new WaitingForPlayersState(this));
	}

	private void SetStateLocked(ILobbyState newState)
	{
		if (state.GetType() == newState.GetType()) return;
		var previousStateName = state.Name;
		state = newState;
		Console.WriteLine($"Lobby state changed: {previousStateName} -> {state.Name}");
	}

	private bool AreAllPlayersReadyLocked()
	{
		if (players.Count == 0) return false;
		foreach (var player in players.Values)
			if (!player.Ready) return false;
		return true;
	}

	internal bool TransitionToStarting()
	{
		if (!Monitor.IsEntered(_lock)) throw new InvalidOperationException("Lobby lock is required.");
		if (state is not ReadyState) return false;
		SetStateLocked(new StartingState(this));
		return true;
	}

	internal bool StartGameFromState()
	{
		if (!Monitor.IsEntered(_lock)) throw new InvalidOperationException("Lobby lock is required.");
		if (state is not StartingState || !AreAllPlayersReadyLocked()) return false;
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

	public async Task SetReadyAsync(int playerId, bool ready)
	{
		lock (_lock)
		{
			if (!players.TryGetValue(playerId, out var player))
				return;

			player.Ready = ready;
			RefreshStateLocked();
		}

		await NotifyAsync(LobbyChange.ReadyChanged);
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

	public bool IsReady()
	{
		lock (_lock)
		{
			return AreAllPlayersReadyLocked();
		}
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
			SetStateLocked(new WaitingForPlayersState(this));
		}
	}
}
