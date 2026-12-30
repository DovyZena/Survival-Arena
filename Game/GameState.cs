using MyGame.Interpreter;

namespace MyGame;

public class GameState
{
    private readonly object _lock = new();
    private MapType currentMapType;
    private readonly Dictionary<string, ICommandExpression> _commandExpressions = new(StringComparer.OrdinalIgnoreCase)
    {
        ["/spawn"] = new SpawnExpression(),
        ["/build"] = new BuildExpression(),
        ["/give"] = new GiveExpression(),
        ["/help"] = new HelpExpression()
    };

    public Dictionary<int, Player> Players { get; } = new();
    public Dictionary<string, int> ConnToPlayer { get; } = new();

    public int Width { get; } = 2400;
    public int Height { get; } = 1800;

    public Map? Map { get; private set; }
    public PlayerGroup? Team { get; private set; }

    public void InitializeFromLobby(List<Player> lobbyPlayers, MapType mapType, GameMode gameMode = GameMode.FreeForAll)
    {
        lock (_lock)
        {
            currentMapType = mapType;
            Players.Clear();
            ConnToPlayer.Clear();
            Team = gameMode == GameMode.Team ? new PlayerGroup() : null;

            IMapBuilder mapBuilder = mapType switch
            {
                MapType.Space => new SpaceMapBuilder(),
                MapType.TestLab => new TestLabMapBuilder(),
                _ => new DefaultMapBuilder()
            };
            Map = new MapDirector().Construct(mapBuilder, Width, Height);

            foreach (var lobbyPlayer in lobbyPlayers)
            {
                var player = new Player
                {
                    Id = lobbyPlayer.Id,
                    ConnectionId = lobbyPlayer.ConnectionId,
                    User = lobbyPlayer.User,
                    Ready = lobbyPlayer.Ready,

                    // Starting positions
                    X = GetStartX(lobbyPlayer.Id),
                    Y = GetStartY(lobbyPlayer.Id),

                    VX = 0,
                    VY = 0,

                    Health = 1,
                    MaxHealth = 1,
                    Score = 0,
                    Speed = 200f
                };

                Players[player.Id] = player;
                ConnToPlayer[player.ConnectionId] = player.Id;
                Team?.Add(player);
            }
            if (Map != null)
                Map.TestLabPlayers = Players.Values.ToList();
        }
    }

    public string ExecuteTerminalMapCommand(string command)
    {
        lock (_lock)
        {
            if (Map == null || currentMapType != MapType.TestLab)
                return "Start a game on the Test Lab map before entering map commands.";
            var playerId = Players.Values.FirstOrDefault(player => player.Health > 0)?.Id
                ?? Players.Keys.FirstOrDefault();
            if (playerId == 0) return "There are no players in the active game.";
            var tokens = command.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            if (tokens.Length == 0) return "Enter a command. Use /help for commands.";

            return _commandExpressions.TryGetValue(tokens[0], out var expression)
                ? expression.Interpret(Map, tokens.Skip(1).ToArray(), playerId)
                : "Unknown command. Use /help for commands.";
        }
    }

    private float GetStartX(int id)
    {
        return id switch
        {
            1 => 300,
            2 => 2100,
            3 => 1200,
            4 => 1650,
            _ => 300
        };
    }

    private float GetStartY(int id)
    {
        return 900;
    }

    public void RemovePlayer(string connectionId)
    {
        lock (_lock)
        {
            if (ConnToPlayer.TryGetValue(connectionId, out var pid))
            {
                ConnToPlayer.Remove(connectionId);
                if (Players.TryGetValue(pid, out var player))
                    Team?.Remove(player);
                Players.Remove(pid);
            }
        }
    }

    public void RebindPlayerConnection(int playerId, string connectionId)
    {
        lock (_lock)
        {
            if (!Players.TryGetValue(playerId, out var player))
                return;

            ConnToPlayer.Remove(player.ConnectionId);
            player.ConnectionId = connectionId;
            ConnToPlayer[connectionId] = playerId;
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
                if (player.Health <= 0)
                    return;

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
                    .Select(p =>
                    {
                        ISkin skin = new SkinProxy(p.Skin);
                        return new PlayerSnapshot
                        {
                            Id = p.Id,
                            Name = p.Name,
                            X = p.X,
                            Y = p.Y,
                            Health = p.Health,
                            Score = p.Score,
                            Skin = p.Skin,
                            SkinColor = skin.PreviewColor,
                            SkinShape = skin.Shape,
                            SkinIcon = skin.Icon,
                            Ability = p.ActiveAbility?.Name
                        };
                    })
                    .ToList(),
                Abilities = (Map?.Abilities ?? [])
                    .Select(a => new AbilitySnapshot
                    {
                        Name = a.Name,
                        X = a.X,
                        Y = a.Y
                    })
                    .ToList(),
                Walls = (Map?.Walls ?? [])
                    .Select(w => new WallSnapshot
                    {
                        X = w.X,
                        Y = w.Y,
                        Width = w.Width,
                        Height = w.Height,
                        IsRound = w.IsRound,
                        Color = w.Theme.Color,
                        GlowIntensity = w.Theme.GlowIntensity
                    })
                    .ToList(),
                Enemies = (Map?.Enemies ?? [])
                    .Select(e => new EnemySnapshot
                    {
                        Type = e.Type,
                        Color = e.Color,
                        X = e.X,
                        Y = e.Y,
                        Width = e.Width,
                        Height = e.Height,
                        EffectType = e.Flyweight.EffectType,
                        ParticleColor = e.Flyweight.EffectType == "sparkles"
                            ? e.Color
                            : e.Flyweight.ParticleColor,
                        ParticleCount = e.Flyweight.ParticleCount,
                        EffectTime = e.EffectTime,
                        HorizontalDirection = e.HorizontalDirection,
                        TimeRemaining = e switch
                        {
                            Bomb bomb => bomb.TimeRemaining,
                            SpaceBomb bomb => bomb.TimeRemaining,
                            _ => null
                        }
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
                MovePlayer(player, seconds);
            }

            Map?.Update(seconds, Players.Values);
        }
    }

    public bool AreAllPlayersDead()
    {
        lock (_lock)
        {
            if (Players.Count == 0)
                return true;

            foreach (var player in Players.Values)
                if (player.Health > 0)
                    return false;

            return true;
        }
    }

    private void MovePlayer(Player player, float seconds)
    {
        if (player.Health <= 0)
            return;

        var deltaX = player.VX * seconds;
        var deltaY = player.VY * seconds;

        if (player.CanPassWalls || Map == null)
        {
            player.X = Math.Clamp(player.X + deltaX, 0, Width - 50);
            player.Y = Math.Clamp(player.Y + deltaY, 0, Height - 50);
            return;
        }

        MoveAxis(player, deltaX, horizontal: true);
        MoveAxis(player, deltaY, horizontal: false);
    }

    private void MoveAxis(Player player, float distance, bool horizontal)
    {
        var remaining = distance;

        while (Math.Abs(remaining) > 0.001f)
        {
            var step = Math.Clamp(remaining, -10f, 10f);
            var nextX = horizontal
                ? Math.Clamp(player.X + step, 0, Width - 50)
                : player.X;
            var nextY = horizontal
                ? player.Y
                : Math.Clamp(player.Y + step, 0, Height - 50);

            if (Map!.IntersectsWall(nextX, nextY, 50, 50))
            {
                var safeFraction = 0f;
                var blockedFraction = 1f;

                for (var i = 0; i < 20; i++)
                {
                    var fraction = (safeFraction + blockedFraction) / 2f;
                    var testX = horizontal
                        ? Math.Clamp(player.X + step * fraction, 0, Width - 50)
                        : player.X;
                    var testY = horizontal
                        ? player.Y
                        : Math.Clamp(player.Y + step * fraction, 0, Height - 50);

                    if (Map.IntersectsWall(testX, testY, 50, 50))
                        blockedFraction = fraction;
                    else
                        safeFraction = fraction;
                }

                if (horizontal)
                    player.X = Math.Clamp(player.X + step * safeFraction, 0, Width - 50);
                else
                    player.Y = Math.Clamp(player.Y + step * safeFraction, 0, Height - 50);

                break;
            }

            player.X = nextX;
            player.Y = nextY;
            remaining -= step;
        }
    }

    public class Snapshot
    {
        public List<PlayerSnapshot> Players { get; set; } = new();
        public List<AbilitySnapshot> Abilities { get; set; } = new();
        public List<WallSnapshot> Walls { get; set; } = new();
        public List<EnemySnapshot> Enemies { get; set; } = new();
    }

    public class AbilitySnapshot
    {
        public string Name = "";
        public float X;
        public float Y;
    }

    public class WallSnapshot
    {
        public float X;
        public float Y;
        public float Width;
        public float Height;
        public bool IsRound;
        public string Color = "";
        public float GlowIntensity;
    }

    public class EnemySnapshot
    {
        public string Type = "";
        public string Color = "Red";
        public float X;
        public float Y;
        public float Width;
        public float Height;
        public double? TimeRemaining;
        public string EffectType = "";
        public string ParticleColor = "";
        public int ParticleCount;
        public float EffectTime;
        public float HorizontalDirection;
    }

    public class PlayerSnapshot
    {
        public int Id;
        public string Name = "";
        public float X;
        public float Y;
        public int Health;
        public int Score;
        public string Skin = "Blue";
        public string SkinColor = "Blue";
        public string SkinShape = "square";
        public string SkinIcon = "";
        public string? Ability;
    }
}
