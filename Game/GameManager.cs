namespace MyGame;

public class GameManager
{
    private static GameManager? instance;

    private readonly Lobby _lobby;
    private readonly GameState _gameState;
    public GameTimer Timer { get; } = new();
    public ConcreteGameMediator? Mediator { get; private set; }
    public Scoreboard? Scoreboard => Mediator?.Scoreboard;

    public void SetMediator(ConcreteGameMediator mediator) => Mediator = mediator;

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

        if (!_lobby.StartGame())
            return false;

        var players = _lobby.GetPlayers();

        _gameState.InitializeFromLobby(players, _lobby.SelectedMap, _lobby.SelectedGameMode);

        Mediator?.Scoreboard?.Reset();
        foreach (var player in _gameState.Players.Values)
        {
            Mediator?.SetPlayer(player);
            Mediator?.Scoreboard?.RegisterPlayer(player.Id, player.Name);
        }

        CreateMap();

        _gameRunning = true;
        Timer.Start();

        return true;
    }

    public void EndGame()
    {
        _lobby.GetMediator()?.Notify(_lobby, "GameEnded");
        _gameRunning = false;
        Timer.Stop();
        _lobby.EndGameState();
    }

    public void RestartGame()
    {
        if (!_gameRunning)
            return;

        var players = _lobby.GetPlayers();

        _gameState.InitializeFromLobby(players, _lobby.SelectedMap, _lobby.SelectedGameMode);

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
