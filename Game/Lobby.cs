namespace MyGame;

public class Lobby
{
    private static readonly Lobby instance = new Lobby();
    private readonly object _lock = new();

    private readonly Dictionary<int, Player> players = new();

    private int nextPlayerId = 1;

    public int MaxPlayers { get; } = 3;

    private Lobby()
    {
    }

    public static Lobby GetInstance()
    {
        return instance;
    }

    public int AddPlayer(string connectionId)
    {
        lock (_lock)
        {
            // Don't add the same connection twice
            var existing = players.Values
                .FirstOrDefault(p => p.ConnectionId == connectionId);

            if (existing != null)
                return existing.Id;

            if (players.Count >= MaxPlayers)
                return 0;

            int id = nextPlayerId++;

            players[id] = new Player
            {
                Id = id,
                ConnectionId = connectionId,
                Name = $"Player {id}",
                Ready = false
            };

            return id;
        }
    }

    public void SetPlayerName(int playerId, string name)
    {
        lock (_lock)
        {
            if (players.TryGetValue(playerId, out var player))
            {
                player.Name = name;
            }
        }
    }

    public void SetReady(int playerId, bool ready)
    {
        lock (_lock)
        {
            if (players.TryGetValue(playerId, out var player))
            {
                player.Ready = ready;
            }
        }
    }

    public void RemovePlayer(string connectionId)
    {
        lock (_lock)
        {
            var player = players.Values
                .FirstOrDefault(p => p.ConnectionId == connectionId);

            if (player != null)
            {
                players.Remove(player.Id);
            }
        }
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
            // Return copies, not the actual lobby objects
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