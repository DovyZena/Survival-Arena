using MyGame.Iterators;

namespace MyGame;

public class PlayerGroup : PlayerComponent, IIterableCollection<Player>
{
    public const int StartingHealth = 1;

    private readonly List<PlayerComponent> _players = new();
    private PlayerGroup? _healthPoolOwner;
    private int _health = StartingHealth;

    public int Health => _healthPoolOwner?.Health ?? _health;
    public IReadOnlyList<PlayerComponent> Players => _players;

    public void Add(PlayerComponent player)
    {
        ArgumentNullException.ThrowIfNull(player);
        if (!_players.Contains(player))
        {
            if (ReferenceEquals(player, this) ||
                player is PlayerGroup childGroup && childGroup.Contains(this))
                throw new InvalidOperationException("Adding this component would create a cycle.");

            _players.Add(player);
            if (player is Player individual)
            {
                individual.SharedHealthGroup = this;
                individual.Health = Health;
            }
            else if (player is PlayerGroup group)
            {
                group._healthPoolOwner = _healthPoolOwner ?? this;
                group.SynchronizeHealth();
            }
        }
    }

    private bool Contains(PlayerComponent component) =>
        _players.Contains(component) ||
        _players.OfType<PlayerGroup>().Any(group => group.Contains(component));

    public bool Remove(PlayerComponent player)
    {
        if (!_players.Remove(player))
            return false;

        if (player is Player individual)
        {
            individual.SharedHealthGroup = null;
            individual.Health = Health;
        }
        else if (player is PlayerGroup group)
        {
            group._healthPoolOwner = null;
            group.SynchronizeHealth();
        }

        return true;
    }

    public override int GetHealth() => Health;

    public override void TakeDamage(int amount) => ApplyDamage(amount);

    internal void ApplyDamage(Player target, int amount)
    {
        if (amount <= 0 || Health <= 0)
            return;

        if (target.ShieldHits > 0)
        {
            target.ShieldHits--;
            return;
        }

        ApplyDamage(amount);
    }

    private void ApplyDamage(int amount)
    {
        if (amount <= 0 || Health <= 0)
            return;

        var owner = _healthPoolOwner ?? this;
        owner._health = Math.Max(0, owner._health - amount);
        owner.SynchronizeHealth();
    }

    // Iterator: gives out an iterator over every Player leaf in this tree
    public IIterator<Player> CreateIterator() => new PlayerTreeIterator(this);

    private void SynchronizeHealth()
    {
        var names = new List<string>();
        var iterator = CreateIterator();
        while (iterator.HasNext())
        {
            var player = iterator.Next();
            player.Health = Health;
            names.Add(player.Name);
        }

        if (names.Count > 0)
            Console.WriteLine($"[Iterator] PlayerTreeIterator set health {Health} for: {string.Join(", ", names)}");
    }

    public override bool IsAlive() => Health > 0;
}
