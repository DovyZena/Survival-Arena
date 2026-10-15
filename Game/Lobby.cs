using MyGame.Events;

namespace MyGame;

public class Lobby
{
	private static readonly Lobby instance = new Lobby();
	private readonly object _lock = new();

	private readonly Dictionary<int, Player> players = new();
	private readonly List<ILobbyObserver> observers = new();

	private int nextPlayerId = 1;

	public int MaxPlayers { get; } = 3;

	private Lobby()
	{
	}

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

	public async Task<int> AddPlayerAsync(string connectionId)
	{
		int id;

		lock (_lock)
		{
			var existing = players.Values
				.FirstOrDefault(p => p.ConnectionId == connectionId);

			if (existing != null)
				return existing.Id;

			if (players.Count >= MaxPlayers)
				return 0;

			id = nextPlayerId++;

			players[id] = new Player
			{
				Id = id,
				ConnectionId = connectionId,
				Name = $"Player {id}",
				Ready = false
			};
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
		}

		await NotifyAsync(LobbyChange.ReadyChanged);
	}

	public async Task RemovePlayerAsync(string connectionId)
	{
		lock (_lock)
		{
			var player = players.Values
				.FirstOrDefault(p => p.ConnectionId == connectionId);

			if (player == null)
				return;

			players.Remove(player.Id);
		}

		await NotifyAsync(LobbyChange.PlayerLeft);
	}

	public bool IsFull()
	{
		lock (_lock)
		{
			return players.Count >= MaxPlayers;
		}
	}

	public bool IsReady()
	{
		lock (_lock)
		{
			return players.Count > 0 &&
				   players.Values.All(p => p.Ready);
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
				Name = p.Name,
				Ready = p.Ready,
				Color = p.Color
			})
			.ToList();
	}

	public void Clear()
	{
		lock (_lock)
		{
			players.Clear();
			nextPlayerId = 1;
		}
	}
}
