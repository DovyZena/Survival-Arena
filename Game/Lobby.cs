namespace MyGame;

public class Lobby
{
    private static readonly Lobby instance = new Lobby();
    private static readonly string[] DefaultSkins = { "Red", "Blue", "Green", "Orange" };
    private readonly object _lock = new();

    private readonly Dictionary<int, Player> players = new();
    private readonly Dictionary<int, string> sessionTokens = new();

    private int nextPlayerId = 1;

    public int MaxPlayers { get; } = 4;

    private Lobby()
    {
    }

    public static Lobby GetInstance()
    {
        return instance;
    }

    public int AddPlayer(string connectionId, string sessionToken)
    {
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
                return returning.Id;
            }

            if (players.Count >= MaxPlayers)
                return 0;

            int id = nextPlayerId++;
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

    public bool RemovePlayer(string connectionId)
    {
        lock (_lock)
        {
            var player = players.Values
                .FirstOrDefault(p => p.ConnectionId == connectionId);

            if (player != null)
            {
                players.Remove(player.Id);
                sessionTokens.Remove(player.Id);
                return true;
            }

            return false;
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
        }
    }
}
