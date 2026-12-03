namespace MyGame;

public interface ILobbyState
{
    string Name { get; }
    bool CanJoin { get; }
    bool CanChangeReady { get; }
    void AddUser();
    void RemoveUser();
    void ReadyChanged();
    bool StartGame();
    void EndGame();
}
