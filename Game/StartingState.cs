namespace MyGame;

public sealed class StartingState : ILobbyState
{
    private readonly Lobby _lobby;
    public StartingState(Lobby lobby)
    {
        _lobby = lobby;
    }

    public string Name { get { return nameof(StartingState); } }
    public bool CanJoin => false;
    public bool CanChangeReady => false;

    public void AddUser()
    {
        _lobby.RefreshState();
    }

    public void RemoveUser()
    {
        _lobby.RefreshState();
    }

    public void ReadyChanged() { }

    public bool StartGame()
    {
        return _lobby.StartGameFromState();
    }
}
