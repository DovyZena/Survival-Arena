namespace MyGame;

public sealed class WaitingForPlayersState : ILobbyState
{
    private readonly Lobby _lobby;
    public WaitingForPlayersState(Lobby lobby)
    {
        _lobby = lobby;
    }

    public string Name { get { return nameof(WaitingForPlayersState); } }
    public bool CanJoin => true;
    public bool CanChangeReady => true;

    public void AddUser()
    {
        _lobby.RefreshState();
    }

    public void RemoveUser()
    {
        _lobby.RefreshState();
    }

    public void ReadyChanged() => _lobby.RefreshState();

    public bool StartGame()
    {
        return false;
    }
}
