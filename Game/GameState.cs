namespace MyGame;

public class GameState
{
    private readonly object _lock = new();

    public Dictionary<int, Player> Players { get; } = new();
    public Dictionary<string, int> ConnToPlayer { get; } = new();

    public int Width { get; } = 800;
    public int Height { get; } = 600;

    public Map? Map { get; private set; }

    public void InitializeFromLobby(List<Player> lobbyPlayers)
    {
        lock (_lock)
        {
            Players.Clear();
            ConnToPlayer.Clear();

            Map = new Map(Width, Height);

            foreach (var lobbyPlayer in lobbyPlayers)
            {
                var player = new Player
                {
                    Id = lobbyPlayer.Id,
                    ConnectionId = lobbyPlayer.ConnectionId,
                    Name = lobbyPlayer.Name,
                    Ready = lobbyPlayer.Ready,

                    // Starting positions
                    X = GetStartX(lobbyPlayer.Id),
                    Y = GetStartY(lobbyPlayer.Id),

                    VX = 0,
                    VY = 0,

                    Color = GetPlayerColor(lobbyPlayer.Id),

                    Health = 100,
                    MaxHealth = 100,
                    Coins = 0,
                    Score = 0,
                    Speed = 200f
                };

                Players[player.Id] = player;
                ConnToPlayer[player.ConnectionId] = player.Id;
            }
        }
    }

    private float GetStartX(int id)
    {
        return id switch
        {
            1 => 100,
            2 => 700,
            3 => 500,
            _ => 100
        };
    }

    private float GetStartY(int id)
    {
        return 300;
    }

    private string GetPlayerColor(int id)
    {
        return id switch
        {
            1 => "Blue",
            2 => "Red",
            3 => "Green",
            _ => "White"
        };
    }

    public void RemovePlayer(string connectionId)
    {
        lock (_lock)
        {
            if (ConnToPlayer.TryGetValue(connectionId, out var pid))
            {
                ConnToPlayer.Remove(connectionId);
                Players.Remove(pid);
            }
        }
    }

    public void SetInput(string connectionId, float vx, float vy)
    {
        lock (_lock)
        {
            if (!ConnToPlayer.TryGetValue(connectionId, out var pid))
                return;

            if (Players.TryGetValue(pid, out var player))
            {
                player.Move(vx, vy);
            }
        }
    }

    public Snapshot GetSnapshot()
    {
        lock (_lock)
        {
            return new Snapshot
            {
                Players = Players.Values
                    .Select(p => new PlayerSnapshot
                    {
                        Id = p.Id,
                        Name = p.Name,
                        X = p.X,
                        Y = p.Y,
                        Health = p.Health,
                        Score = p.Score,
                        Color = p.Color,
                        Ability = p.ActiveAbility?.Name
                    })
                    .ToList(),
                Abilities = (Map?.Abilities ?? [])
                    .Select(a => new AbilitySnapshot
                    {
                        Name = a.Name,
                        X = a.X,
                        Y = a.Y
                    })
                    .ToList()
            };
        }
    }

    public void Tick(float seconds)
    {
        lock (_lock)
        {
            foreach (var player in Players.Values)
            {
                player.X += player.VX * seconds;
                player.Y += player.VY * seconds;

                player.X = Math.Clamp(player.X, 0, Width - 50);

                player.Y = Math.Clamp(player.Y, 0, Height - 50);
            }

            Map?.Update(seconds, Players.Values);
        }
    }

    public class Snapshot
    {
        public List<PlayerSnapshot> Players { get; set; } = new();
        public List<AbilitySnapshot> Abilities { get; set; } = new();
    }

    public class AbilitySnapshot
    {
        public string Name = "";
        public float X;
        public float Y;
    }

    public class PlayerSnapshot
    {
        public int Id;
        public string Name = "";
        public float X;
        public float Y;
        public int Health;
        public int Score;
        public string Color = "Blue";
        public string? Ability;
    }
}