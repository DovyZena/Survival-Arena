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
        EvaluateReadiness();
    }

    public void RemoveUser()
    {
        EvaluateReadiness();
    }

    public void ReadyChanged() => EvaluateReadiness();

    private void EvaluateReadiness()
    {
        if (!_lobby.AreAllPlayersReady())
            _lobby.ChangeState(new WaitingForPlayersState(_lobby));
    }

    public bool StartGame()
    {
        if (!_lobby.AreAllPlayersReady())
        {
            _lobby.ChangeState(new WaitingForPlayersState(_lobby));
            return false;
        }

        _lobby.ChangeState(new StartingState(_lobby));
        return true;
    }

    public void EndGame() => _lobby.ChangeState(new WaitingForPlayersState(_lobby));
}
