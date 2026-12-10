namespace MyGame;

public sealed class BuySkinCommand : ICommand
{
    private readonly User _user;
    private readonly string _skin;
    private readonly int _price;
    private IUserMemento? _backup;

    public BuySkinCommand(User user, string skin, int price)
    {
        _user = user;
        _skin = skin;
        _price = price;
    }

    public bool Execute()
    {
        if (_backup != null)
            return false;

        var snapshot = _user.SaveState();
        if (!_user.TryBuySkin(_skin, _price))
            return false;

        _backup = snapshot;
        return true;
    }

    public void Undo()
    {
        if (_backup == null)
            return;

        _user.RestoreState(_backup);
        _backup = null;
    }
}