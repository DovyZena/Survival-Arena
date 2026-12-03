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
        ReevaluateAfterPlayerChange();
    }

    public void RemoveUser()
    {
        ReevaluateAfterPlayerChange();
    }

    public void ReadyChanged() { }

    private void ReevaluateAfterPlayerChange()
    {
        _lobby.ChangeState(_lobby.AreAllPlayersReady()
            ? new ReadyState(_lobby)
            : new WaitingForPlayersState(_lobby));
    }

    public bool StartGame()
    {
        if (!_lobby.AreAllPlayersReady())
        {
            _lobby.ChangeState(new WaitingForPlayersState(_lobby));
            return false;
        }

        _lobby.ChangeState(new InGameState(_lobby));
        return true;
    }

    public void EndGame() => _lobby.ChangeState(new WaitingForPlayersState(_lobby));
}
