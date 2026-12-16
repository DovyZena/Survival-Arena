namespace MyGame;

public sealed class EquipSkinCommand : ICommand
{
    private readonly User _user;
    private readonly string _skin;
    private IUserMemento? _backup;

    public EquipSkinCommand(User user, string skin)
    {
        _user = user;
        _skin = skin;
    }

    public bool Execute()
    {
        if (_backup != null)
            return false;

        var snapshot = _user.SaveState();
        if (!_user.TryEquipSkin(_skin))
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