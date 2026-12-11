using MyGame.Abilities;
using MyGame.Interpreter;

namespace MyGame;

public class Map
{
    private const int PlayerSize = 50;
    public const int AbilitySize = 30;

    // Map uses the factory and never calls "new SpeedBoostAbility()" itself
    private readonly AbilityFactory abilityFactory = new();
    private readonly List<Ability> abilities = new();
    private readonly List<Wall> walls = new();
    private readonly List<Enemy> enemies = new();
    private readonly Dictionary<Enemy, (IEnemy Decorator, float Timer)> rocketSpeedDecorators = new();
    private readonly Random random = new();
    private readonly bool useSpaceEnemies;
    private readonly bool isTestLab;
    private readonly Dictionary<string, (float Interval, float Timer)> testLabSpawns = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string, ICommandExpression> expressions = new(StringComparer.OrdinalIgnoreCase)
    {
        ["/spawn"] = new SpawnExpression(), ["/build"] = new BuildExpression(),
        ["/give"] = new GiveExpression(), ["/help"] = new HelpExpression()
    };

    private float abilitySpawnTimer;

    public int Width { get; }
    public int Height { get; }
    public float AbilitySpawnInterval { get; set; } = 2f;

    public IReadOnlyList<Ability> Abilities => abilities;
    public IReadOnlyList<Wall> Walls => walls;
    public IReadOnlyList<Enemy> Enemies => enemies;
    public float EnemySpawnInterval { get; set; } = 1.8f;
    private float enemySpawnTimer;
    private int enemySpawnIndex;

    public Map(int width, int height, bool useSpaceEnemies = false, bool isTestLab = false)
    {
        Width = width;
        Height = height;
        this.useSpaceEnemies = useSpaceEnemies;
        this.isTestLab = isTestLab;
    }

    public string ExecuteCommand(string command, int playerId)
    {
        var tokens = command.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        if (tokens.Length == 0) return "Enter a command. Use /help for commands.";
        return expressions.TryGetValue(tokens[0], out var expression)
            ? expression.Interpret(this, tokens.Skip(1).ToArray(), playerId)
            : "Unknown command. Use /help for commands.";
    }

    public string ConfigureEnemySpawn(string type, float interval)
    {
        if (!isTestLab) return "Enemy spawning can only be configured in Test Lab.";
        if (!IsEnemyType(type)) return "Enemy type must be Lazer, Bomb, or Rocket.";
        if (!float.IsFinite(interval) || interval <= 0 || interval > 3600) return "Interval must be greater than 0 and at most 3600 seconds.";
        type = type.Equals("Lazer", StringComparison.OrdinalIgnoreCase) ? "Lazer" : type.Equals("Bomb", StringComparison.OrdinalIgnoreCase) ? "Bomb" : "Rocket";
        testLabSpawns[type] = (interval, 0);
        return $"{type} enemies will spawn every {interval:0.##} seconds.";
    }

    public string BuildTestWall(string wallType, float x, float y)
    {
        if (!isTestLab) return "Walls can only be built in Test Lab.";
        const int size = 80;
        if (!float.IsFinite(x) || !float.IsFinite(y) || x < 0 || y < 0 || x + size > Width || y + size > Height)
            return $"Coordinates must leave room for an {size}x{size} wall within the map.";
        if (!wallType.Equals("Static", StringComparison.OrdinalIgnoreCase) && !wallType.Equals("Moving", StringComparison.OrdinalIgnoreCase))
            return "Wall type must be Static or Moving.";
        var theme = useSpaceEnemies ? (IWallTheme)new SpaceWallTheme() : new DefaultWallTheme();
        Wall wall = wallType.Equals("Moving", StringComparison.OrdinalIgnoreCase)
            ? new MovingWall(x, y, size, size, theme)
            : new StaticWall(x, y, size, size, theme);
        AddWall(wall);
        return $"Built {wallType} wall at ({x:0}, {y:0}).";
    }

    public string GiveAbility(string type, int playerId)
    {
        if (!Enum.TryParse<AbilityType>(type, true, out var abilityType) || !Enum.IsDefined(abilityType))
            return "Buff type must be SpeedBoost, Shield, or Ghost.";
        var player = TestLabPlayers?.FirstOrDefault(p => p.Id == playerId);
        if (player == null) return "Player is not in this game.";
        if (player.ActiveAbility != null) return "Player already has an active buff.";
        var ability = abilityFactory.CreateAbility(abilityType);
        ability.Active = true;
        player.ActiveAbility = ability;
        ability.Activate(player);
        return $"Gave {abilityType} to player {playerId}.";
    }

    internal IReadOnlyList<Player>? TestLabPlayers { get; set; }
    internal static bool IsEnemyType(string type) => type.Equals("Lazer", StringComparison.OrdinalIgnoreCase) || type.Equals("Bomb", StringComparison.OrdinalIgnoreCase) || type.Equals("Rocket", StringComparison.OrdinalIgnoreCase);

    public void AddWall(Wall wall)
    {
        walls.Add(wall);
    }

    public Ability? AddAbility(AbilityType type)
    {
        Ability ability = abilityFactory.CreateAbility(type);

        for (var attempt = 0; attempt < 100; attempt++)
        {
            if (Width < AbilitySize || Height < AbilitySize)
                return null;

            var x = random.Next(0, Width - AbilitySize + 1);
            var y = random.Next(0, Height - AbilitySize + 1);

            if (IntersectsWall(x, y, AbilitySize, AbilitySize))
                continue;

            ability.X = x;
            ability.Y = y;
            abilities.Add(ability);
            return ability;
        }

        return null;
    }

    public bool IntersectsWall(float x, float y, float width, float height)
    {
        return walls.Any(wall => wall.IsRound
            ? CircleIntersectsRectangle(wall, x, y, width, height)
            : x < wall.X + wall.Width && wall.X < x + width &&
              y < wall.Y + wall.Height && wall.Y < y + height);
    }

    private static bool CircleIntersectsRectangle(Wall circle, float x, float y, float width, float height)
    {
        var centerX = circle.X + circle.Width / 2f;
        var centerY = circle.Y + circle.Height / 2f;
        var closestX = Math.Clamp(centerX, x, x + width);
        var closestY = Math.Clamp(centerY, y, y + height);
        var deltaX = centerX - closestX;
        var deltaY = centerY - closestY;
        var radius = Math.Min(circle.Width, circle.Height) / 2f;

        return deltaX * deltaX + deltaY * deltaY < radius * radius;
    }

    public void Update(float seconds, IEnumerable<Player> players)
    {
        var playerList = players.ToList();
        if (isTestLab) TestLabPlayers = playerList;

        foreach (var wall in walls)
        {
            wall.Update(seconds);
        }

        if (isTestLab) SpawnTestLabEnemies(seconds, playerList);
        else SpawnEnemies(seconds, playerList);
        var splitLasers = new List<Enemy>();
        var bombFragments = new List<Enemy>();
        foreach (var enemy in enemies.ToArray())
        {
            if (rocketSpeedDecorators.TryGetValue(enemy, out var speedBoost))
            {
                var timer = speedBoost.Timer + seconds;
                while (timer >= 1f)
                {
                    speedBoost.Decorator.increaseSpeed();
                    timer -= 1f;
                }
                rocketSpeedDecorators[enemy] = (speedBoost.Decorator, timer);
            }

            enemy.Update(seconds);

            if (enemy.IsDestroyed)
                bombFragments.AddRange(CreateBombFragments(enemy));

            if (!enemy.IsDestroyed && enemy.SplitsOnWallHit && IntersectsWall(enemy.X, enemy.Y, enemy.Width, enemy.Height))
            {
                splitLasers.AddRange(CreateLaserSplits(enemy, seconds));
                enemy.Destroy();
            }
        }

        for (var index = enemies.Count - 1; index >= 0; index--)
        {
            var enemy = enemies[index];
            if (!enemy.IsDestroyed && !HasEnemyCollision(enemy, playerList))
                continue;

            rocketSpeedDecorators.Remove(enemy);
            enemies.RemoveAt(index);
        }

        enemies.AddRange(splitLasers.Where(clone => !IntersectsWall(clone.X, clone.Y, clone.Width, clone.Height)));
        enemies.AddRange(bombFragments.Where(fragment => !IntersectsWall(fragment.X, fragment.Y, fragment.Width, fragment.Height)));

        if (!isTestLab) SpawnAbilities(seconds);
        ExpireAbilities(seconds);

        foreach (var player in playerList)
        {
            UpdateActiveAbility(player, seconds);
            TryPickUp(player);
        }
    }

    private void SpawnTestLabEnemies(float seconds, IReadOnlyList<Player> players)
    {
        foreach (var type in testLabSpawns.Keys.ToArray())
        {
            var spawn = testLabSpawns[type];
            spawn.Timer += seconds;
            while (spawn.Timer >= spawn.Interval)
            {
                spawn.Timer -= spawn.Interval;
                SpawnEnemy(type, players);
            }
            testLabSpawns[type] = spawn;
        }
    }

    private void SpawnEnemies(float seconds, IReadOnlyList<Player> players)
    {
        enemySpawnTimer += seconds;
        if (enemySpawnTimer < EnemySpawnInterval)
            return;
        enemySpawnTimer -= EnemySpawnInterval;

        var type = (enemySpawnIndex++ % 3) switch
        {
            0 => "Lazer",
            1 => "Bomb",
            _ => "Rocket"
        };
        SpawnEnemy(type, players);
    }

    private void SpawnEnemy(string type, IReadOnlyList<Player> players)
    {
        var size = type switch { "Lazer" => 8, "Bomb" => 36, _ => 28 };
        var speed = random.Next(120, 301);
        var x = random.Next(0, Math.Max(1, Width - size));
        var y = -size;
        var horizontalDirection = 0f;

        if (type == "Rocket")
        {
            horizontalDirection = random.Next(0, 2) == 0 ? 1 : -1;
            x = horizontalDirection > 0 ? -size : Width;
            y = random.Next(0, Math.Max(1, Height - size + 1));
        }

        if (type == "Bomb")
        {
            var positionFound = false;
            for (var attempt = 0; attempt < 100; attempt++)
            {
                x = random.Next(0, Math.Max(1, Width - size));
                y = random.Next(0, Math.Max(1, Height - size));
                if (!IntersectsWall(x, y, size, size) && !OverlapsPlayer(x, y, size, size, players))
                {
                    positionFound = true;
                    break;
                }
            }
            if (!positionFound)
                return;
        }

        var enemySpeed = type == "Bomb" ? 0 : speed;
        var param1 = type == "Bomb" ? 18 : type == "Lazer" ? 8 : 28;
        var param2 = type == "Bomb" ? 6 : type == "Lazer" ? 48 : 32;
        EnemyFactory factory = useSpaceEnemies
            ? new SpaceEnemyFactory()
            : new DefaultEnemyFactory();
        Enemy enemy = type switch
        {
            "Bomb" => factory.CreateBomb(x, y, enemySpeed, param1, param2),
            "Rocket" => factory.CreateRocket(x, y, enemySpeed, param1, param2),
            "Lazer" => factory.CreateLazer(x, y, enemySpeed, param1, param2),
            _ => throw new ArgumentException($"Unknown enemy type: {type}", nameof(type))
        };
        if (useSpaceEnemies)
            enemy.Color = "purple";
        if (enemy.Type is "Rocket" or "SpaceRocket")
        {
            enemy.HorizontalDirection = horizontalDirection;
            IEnemy decorator = enemy;
            for (var layer = 0; layer < 3; layer++)
                decorator = new EnemySpeedDecorator(decorator);
            rocketSpeedDecorators[enemy] = (decorator, 0f);
        }
        if (enemy.Type == "Lazer")
            enemy.SplitsOnWallHit = true;
        enemies.Add(enemy);
    }

    private static IEnumerable<Enemy> CreateLaserSplits(Enemy laser, float seconds)
    {
        var horizontalDirection = laser.HorizontalDirection == 0 ? 1 : laser.HorizontalDirection;
        foreach (var spread in new[] { -0.5f, 0f, 0.5f })
        {
            var clone = laser.Clone();
            clone.X = laser.X;
            clone.Y = laser.Y;
            clone.VerticalDirection = -1f;
            clone.HorizontalDirection = horizontalDirection * spread;
            clone.SplitsOnWallHit = false;
            clone.Move(seconds);
            yield return clone;
        }
    }

    private static IEnumerable<Enemy> CreateBombFragments(Enemy enemy)
    {
        const float offset = 100f;
        const double fragmentFuse = 1.5;
        var offsets = new[]
        {
            (X: 0f, Y: -offset),
            (X: offset, Y: 0f),
            (X: 0f, Y: offset),
            (X: -offset, Y: 0f)
        };

        if (enemy is Bomb bomb && bomb.CanSpawnCopiesOnExplosion)
        {
            foreach (var offsetPosition in offsets)
            {
                var fragment = bomb.Clone();
                fragment.X += offsetPosition.X;
                fragment.Y += offsetPosition.Y;
                fragment.ResetFuse(fragmentFuse);
                fragment.CanSpawnCopiesOnExplosion = false;
                yield return fragment;
            }
        }
        else if (enemy is SpaceBomb spaceBomb && spaceBomb.CanSpawnCopiesOnExplosion)
        {
            foreach (var offsetPosition in offsets)
            {
                var fragment = spaceBomb.Clone();
                fragment.X += offsetPosition.X;
                fragment.Y += offsetPosition.Y;
                fragment.ResetFuse(fragmentFuse);
                fragment.CanSpawnCopiesOnExplosion = false;
                yield return fragment;
            }
        }
    }

    private bool HasEnemyCollision(Enemy enemy, IReadOnlyList<Player> players)
    {
        var outsideMap = enemy.X + enemy.Width < 0 || enemy.X > Width ||
                         enemy.Y + enemy.Height < 0 || enemy.Y > Height;
        var isRocket = enemy.Type is "Rocket" or "SpaceRocket";
        var hitsWall = !isRocket && !enemy.SplitsOnWallHit &&
                       IntersectsWall(enemy.X, enemy.Y, enemy.Width, enemy.Height);
        if (outsideMap || hitsWall)
            return true;

        foreach (var player in players)
        {
            if (!player.IsAlive())
                continue;

            var overlaps = enemy.X < player.X + PlayerSize && player.X < enemy.X + enemy.Width &&
                           enemy.Y < player.Y + PlayerSize && player.Y < enemy.Y + enemy.Height;
            if (!overlaps)
                continue;

            var damageContext = player.TakeDamage(1, enemy);
            if (damageContext.Blocked && player.CanPassWalls)
                continue; 

            return true;
        }

        return false;
    }

    private static bool OverlapsPlayer(float x, float y, float width, float height, IReadOnlyList<Player> players)
    {
        return players.Any(player =>
            x < player.X + PlayerSize && player.X < x + width &&
            y < player.Y + PlayerSize && player.Y < y + height);
    }

    private void SpawnAbilities(float seconds)
    {
        abilitySpawnTimer += seconds;

        if (abilitySpawnTimer < AbilitySpawnInterval)
            return;

        abilitySpawnTimer = 0;

        var types = Enum.GetValues<AbilityType>();
        AddAbility(types[random.Next(types.Length)]);
    }

    private void ExpireAbilities(float seconds)
    {
        foreach (var ability in abilities)
            ability.Lifetime -= seconds;

        abilities.RemoveAll(a => a.Lifetime <= 0);
    }

    // A player can hold only one ability at a time
    private void TryPickUp(Player player)
    {
        if (player.ActiveAbility != null)
            return;

        var ability = abilities.FirstOrDefault(a =>
            player.X < a.X + AbilitySize && a.X < player.X + PlayerSize &&
            player.Y < a.Y + AbilitySize && a.Y < player.Y + PlayerSize);

        if (ability == null)
            return;

        abilities.Remove(ability);

        ability.Active = true;
        player.ActiveAbility = ability;
        ability.Activate(player);
    }

    private void UpdateActiveAbility(Player player, float seconds)
    {
        var ability = player.ActiveAbility;

        if (ability == null)
            return;

        ability.Duration -= seconds;

        if (ability.Duration > 0)
            return;

        ability.Deactivate(player);
        ability.Active = false;
        player.ActiveAbility = null;

        EjectPlayerFromWalls(player);
    }

    private void EjectPlayerFromWalls(Player player)
    {
        if (!IntersectsWall(player.X, player.Y, PlayerSize, PlayerSize))
            return;

        var candidates = walls.SelectMany(wall => new[]
        {
            (X: wall.X - PlayerSize, Y: player.Y),
            (X: wall.X + wall.Width, Y: player.Y),
            (X: player.X, Y: wall.Y - PlayerSize),
            (X: player.X, Y: wall.Y + wall.Height)
        });

        var validCandidates = candidates
            .Where(position => position.X >= 0 && position.Y >= 0 &&
                               position.X <= Width - PlayerSize &&
                               position.Y <= Height - PlayerSize &&
                               !IntersectsWall(position.X, position.Y, PlayerSize, PlayerSize))
            .OrderBy(position =>
                Math.Pow(position.X - player.X, 2) + Math.Pow(position.Y - player.Y, 2))
            .ToList();

        if (validCandidates.Count > 0)
        {
            var destination = validCandidates[0];
            player.X = destination.X;
            player.Y = destination.Y;
        }
    }
}
