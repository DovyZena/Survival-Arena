namespace MyGame;

public sealed class EquipCommand : ICommand
{
    private readonly Player _player;
    private readonly string _color;
    private string? _previousColor;

    public EquipCommand(Player player, string color)
    {
        _player = player;
        _color = color;
    }

    public bool Execute()
    {
        _previousColor = _player.Color;
        _player.Color = _color;
        return true;
    }

    public void Undo()
    {
        if (_previousColor != null)
        {
            _player.Color = _previousColor;
            _previousColor = null;
        }
    }
}
