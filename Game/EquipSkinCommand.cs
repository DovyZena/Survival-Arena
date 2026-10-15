namespace MyGame;

public sealed class EquipSkinCommand : ICommand
{
    private readonly User _user;
    private readonly string _skin;
    private string? _previousSkin;

    public EquipSkinCommand(User user, string skin)
    {
        _user = user;
        _skin = skin;
    }

    public bool Execute()
    {
        if (!_user.OwnsSkin(_skin))
            return false;

        if (string.Equals(_user.EquippedSkin, _skin, StringComparison.OrdinalIgnoreCase))
            return false;

        _previousSkin = _user.EquippedSkin;
        _user.EquippedSkin = _skin;
        return true;
    }

    public void Undo()
    {
        if (_previousSkin == null)
            return;

        _user.EquippedSkin = _previousSkin;
        _previousSkin = null;
    }
}
