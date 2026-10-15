namespace MyGame;

public sealed class BuySkinCommand : ICommand
{
    private readonly User _user;
    private readonly string _skin;
    private readonly int _price;
    private string? _previousEquippedSkin;
    private bool _executed;

    public BuySkinCommand(User user, string skin, int price)
    {
        _user = user;
        _skin = skin;
        _price = price;
    }

    public bool Execute()
    {
        if (_executed || _price < 0 || _user.OwnsSkin(_skin) || !_user.SpendCoins(_price))
            return false;

        _previousEquippedSkin = _user.EquippedSkin;
        _user.Skins.Add(_skin);
        _executed = true;
        return true;
    }

    public void Undo()
    {
        if (!_executed)
            return;

        if (_previousEquippedSkin != null)
            _user.EquippedSkin = _previousEquippedSkin;

        _user.Skins.RemoveAll(skin => string.Equals(skin, _skin, StringComparison.OrdinalIgnoreCase));
        _user.EarnCoins(_price);
        _executed = false;
    }
}
