using MyGame.Abilities;

namespace MyGame;

public class Map
{
    private const int PlayerSize = 50;
    public const int AbilitySize = 30;

    // Map uses the factory and never calls "new SpeedBoostAbility()" itself
    private readonly AbilityFactory abilityFactory = new();
    private readonly List<Ability> abilities = new();
    private readonly Random random = new();

    private float abilitySpawnTimer;

    public int Width { get; }
    public int Height { get; }
    public float AbilitySpawnInterval { get; set; } = 5f;

    public IReadOnlyList<Ability> Abilities => abilities;

    public Map(int width, int height)
    {
        Width = width;
        Height = height;
    }

    public Ability AddAbility(AbilityType type)
    {
        Ability ability = abilityFactory.CreateAbility(type);

        ability.X = random.Next(0, Width - AbilitySize);
        ability.Y = random.Next(0, Height - AbilitySize);

        abilities.Add(ability);

        return ability;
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

    private static void UpdateActiveAbility(Player player, float seconds)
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
    }
}
