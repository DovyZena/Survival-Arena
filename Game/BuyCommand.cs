namespace MyGame;

public sealed class BuyCommand : ICommand
{
    private readonly Player _player;
    private readonly int _price;
    private bool _executed;

    public BuyCommand(Player player, string color, int price)
    {
        _player = player;
        _ = color;
        _price = price;
    }

    public bool Execute()
    {
        if (_executed || _price < 0 || !_player.SpendCoins(_price))
            return false;

        _executed = true;
        return true;
    }

    public void Undo()
    {
        if (!_executed)
            return;

        _player.EarnCoins(_price);
        _executed = false;
    }
}
