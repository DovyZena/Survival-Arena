using MyGame.Abilities;

namespace MyGame;

public class Map
{
    private const int PlayerSize = 50;
    public const int AbilitySize = 30;

    // Map uses the factory and never calls "new SpeedBoostAbility()" itself
    private readonly AbilityFactory abilityFactory = new();
    private readonly List<Ability> abilities = new();
    private readonly List<Wall> walls = new();
    private readonly Random random = new();

    private float abilitySpawnTimer;

    public int Width { get; }
    public int Height { get; }
    public float AbilitySpawnInterval { get; set; } = 5f;

    public IReadOnlyList<Ability> Abilities => abilities;
    public IReadOnlyList<Wall> Walls => walls;

    public Map(int width, int height)
    {
        Width = width;
        Height = height;
    }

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
        SpawnAbilities(seconds);
        ExpireAbilities(seconds);

        foreach (var player in players)
        {
            UpdateActiveAbility(player, seconds);
            TryPickUp(player);
        }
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
