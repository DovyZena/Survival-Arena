namespace MyGame;

public class User
{
    private readonly Stack<ICommand> _commandHistory = new();

    public string Name { get; set; } = "";
    public int Coins { get; set; }
    public List<string> Skins { get; set; } = new() { "Blue" };
    public string EquippedSkin { get; set; } = "Blue";

    public bool OwnsSkin(string skin) =>
        Skins.Contains(skin, StringComparer.OrdinalIgnoreCase);

    public bool SpendCoins(int amount)
    {
        if (amount < 0 || Coins < amount)
            return false;

        Coins -= amount;
        return true;
    }

    public void EarnCoins(int amount) => Coins += amount;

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
}
