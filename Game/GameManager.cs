namespace MyGame;

public class GameManager
{
    private static GameManager? instance;

    private readonly Lobby _lobby;
    private readonly GameState _gameState;

    private bool _gameRunning;

    private GameManager(Lobby lobby, GameState gameState)
    {
        _lobby = lobby;
        _gameState = gameState;
    }

    public static GameManager GetInstance(Lobby lobby, GameState gameState)
    {
        if (instance == null)
        {
            instance = new GameManager(lobby, gameState);
        }

        return instance;
    }

    public bool StartGame()
    {
        if (_gameRunning)
            return false;

        if (!_lobby.IsReady())
            return false;

        var players = _lobby.GetPlayers();

        if (players.Count == 0)
            return false;

        _gameState.InitializeFromLobby(players, _lobby.SelectedMap);

        CreateMap();

        _gameRunning = true;

        return true;
    }

    public void EndGame()
    {
        _gameRunning = false;
    }

    public void RestartGame()
    {
        if (!_gameRunning)
            return;

        var players = _lobby.GetPlayers();

        _gameState.InitializeFromLobby(players, _lobby.SelectedMap);

        CreateMap();
    }

    public void CreateMap()
    {
        // TODO
    }

    public bool IsRunning()
    {
        return _gameRunning;
    }
}
