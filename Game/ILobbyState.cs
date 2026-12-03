namespace MyGame;

public interface ILobbyState
{
    string Name { get; }
    void AddUser();
    void RemoveUser();
    bool StartGame();
}
