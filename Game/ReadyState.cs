namespace MyGame;

public sealed class ReadyState : ILobbyState
{
    private readonly Lobby _lobby;
    public ReadyState(Lobby lobby)
    {
        _lobby = lobby;
    }

    public string Name { get { return nameof(ReadyState); } }
    public bool CanJoin => false;
    public bool CanChangeReady => true;

    public void AddUser()
    {
        _lobby.ReturnToWaitingState();
    }

    public void RemoveUser()
    {
        _lobby.RefreshState();
    }

    public void ReadyChanged() => _lobby.RefreshState();

    public bool StartGame()
    {
        return _lobby.TransitionToStarting();
    }
}
