namespace MyGame;

public sealed class InGameState : ILobbyState
{
    private readonly Lobby _lobby;
    public InGameState(Lobby lobby)
    {
        _lobby = lobby;
    }

    public string Name { get { return nameof(InGameState); } }

    public void AddUser()
    {
        _lobby.RefreshState();
    }

    public void RemoveUser()
    {
        _lobby.RefreshState();
    }

    public bool StartGame()
    {
        return false;
    }
}
