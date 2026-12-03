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
        EvaluateReadiness();
    }

    public void RemoveUser()
    {
        EvaluateReadiness();
    }

    public void ReadyChanged() => EvaluateReadiness();

    private void EvaluateReadiness()
    {
        if (_lobby.AreAllPlayersReady())
            _lobby.ChangeState(new ReadyState(_lobby));
    }

    public bool StartGame()
    {
        return false;
    }

    public void EndGame() { }
}
