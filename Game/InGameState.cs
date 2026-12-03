namespace MyGame;

public sealed class InGameState : ILobbyState
{
    private readonly Lobby _lobby;
    public InGameState(Lobby lobby)
    {
        _lobby = lobby;
    }

    public string Name { get { return nameof(InGameState); } }
    public bool CanJoin => false;
    public bool CanChangeReady => false;

    public void AddUser()
    {
        // The player set is fixed while a game is running.
    }

    public void RemoveUser()
    {
        // The game remains active until it ends, even if a player disconnects.
    }

    public void ReadyChanged() { }

    public bool StartGame()
    {
        return false;
    }

    public void EndGame() => _lobby.ChangeState(new WaitingForPlayersState(_lobby));
}
