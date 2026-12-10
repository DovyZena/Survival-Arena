namespace MyGame;

public class User
{
    private readonly Stack<ICommand> _commandHistory = new();
    private readonly List<string> _skins;

    public string Name { get; set; }
    public int Coins { get; private set; }
    public IReadOnlyList<string> Skins => _skins.AsReadOnly();
    public string EquippedSkin { get; private set; }

    public User() : this("", 0, "Blue") { }

    public User(string name, int initialCoins, string defaultSkin)
    {
        Name = name;
        Coins = Math.Max(0, initialCoins);
        EquippedSkin = defaultSkin;
        _skins = new List<string> { defaultSkin };
    }

    public bool OwnsSkin(string skin) =>
        _skins.Contains(skin, StringComparer.OrdinalIgnoreCase);

    public bool SpendCoins(int amount)
    {
        if (amount < 0 || Coins < amount)
            return false;

        Coins -= amount;
        return true;
    }

    public void EarnCoins(int amount)
    {
        if (amount > 0)
            Coins += amount;
    }

    public bool TryBuySkin(string skin, int price)
    {
        if (price < 0 || OwnsSkin(skin) || !SpendCoins(price))
            return false;

        _skins.Add(skin);
        return true;
    }

    public bool TryEquipSkin(string skin)
    {
        if (!OwnsSkin(skin) || string.Equals(EquippedSkin, skin, StringComparison.OrdinalIgnoreCase))
            return false;

        EquippedSkin = skin;
        return true;
    }

    public IUserMemento SaveState()
    {
        var memento = new UserMemento(this, Coins, _skins, EquippedSkin);
        Console.WriteLine($"[Memento] Saved state for '{Name}' (Coins={Coins}, Skins={_skins.Count}, Equipped={EquippedSkin})");
        return memento;
    }

    public void RestoreState(IUserMemento memento)
    {
        if (memento is not UserMemento state || !ReferenceEquals(state.Owner, this))
            throw new InvalidOperationException("Invalid memento.");

        Coins = state.Coins;
        _skins.Clear();
        _skins.AddRange(state.Skins);
        EquippedSkin = state.EquippedSkin;

        Console.WriteLine($"[Memento] Restored state for '{Name}' (Coins={Coins}, Skins={_skins.Count}, Equipped={EquippedSkin})");
    }

    public bool ExecuteCommand(ICommand command)
    {
        if (!command.Execute())
            return false;

        _commandHistory.Push(command);
        return true;
    }

    public bool UndoLastCommand()
    {
        if (_commandHistory.Count == 0)
            return false;

        _commandHistory.Pop().Undo();
        return true;
    }

    public bool CanUndo => _commandHistory.Count > 0;

    private sealed class UserMemento : IUserMemento
    {
        public User Owner { get; }
        public int Coins { get; }
        public IReadOnlyList<string> Skins { get; }
        public string EquippedSkin { get; }
        public DateTime CreatedAt { get; } = DateTime.UtcNow;

        public UserMemento(User owner, int coins, List<string> skins, string equippedSkin)
        {
            Owner = owner;
            Coins = coins;
            Skins = new List<string>(skins).AsReadOnly(); 
            EquippedSkin = equippedSkin;
        }
    }
}