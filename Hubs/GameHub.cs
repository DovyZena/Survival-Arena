namespace MyGame.Hubs;

using Microsoft.AspNetCore.SignalR;

public class GameHub : Hub
{
    private readonly GameState _gameState;
    private readonly Lobby _lobby;
    private readonly GameManager _gameManager;

    public GameHub(GameState gameState)
    {
        _gameState = gameState;

        // Your own Singleton implementations
        _lobby = Lobby.GetInstance();

        _gameManager = GameManager.GetInstance(
            _lobby,
            _gameState);
    }

    // =========================
    // JOIN LOBBY
    // =========================

    public async Task<int> Join()
    {
        int playerId =
            _lobby.AddPlayer(Context.ConnectionId);

        if (playerId == 0)
        {
            await Clients.Caller.SendAsync(
                "LobbyFull");

            return 0;
        }

        await Clients.All.SendAsync(
            "LobbyPlayers",
            _lobby.GetPlayers());

        return playerId;
    }


    // =========================
    // SET NAME
    // =========================

    public async Task SetName(string name)
    {
        var player = _lobby
            .GetPlayers()
            .FirstOrDefault(p =>
                p.ConnectionId == Context.ConnectionId);

        if (player == null)
            return;

        _lobby.SetPlayerName(
            player.Id,
            name);

        await Clients.All.SendAsync(
            "LobbyPlayers",
            _lobby.GetPlayers());
    }


    // =========================
    // READY
    // =========================

    public async Task SetReady(bool ready)
    {
        var player = _lobby
            .GetPlayers()
            .FirstOrDefault(p =>
                p.ConnectionId == Context.ConnectionId);

        if (player == null)
            return;

        _lobby.SetReady(
            player.Id,
            ready);

        // Update lobby for everyone
        await Clients.All.SendAsync(
            "LobbyPlayers",
            _lobby.GetPlayers());


        // Check if everybody is ready
        if (_lobby.IsReady())
        {
            bool started =
                _gameManager.StartGame();

            if (started)
            {
                await Clients.All.SendAsync(
                    "GameStarted");
            }
        }
    }


    // =========================
    // PLAYER INPUT
    // =========================

    public Task SendInput(float vx, float vy)
    {
        _gameState.SetInput(
            Context.ConnectionId,
            vx,
            vy);

        return Task.CompletedTask;
    }


    // =========================
    // DISCONNECT
    // =========================

    public override async Task OnDisconnectedAsync(
        Exception? exception)
    {
        _lobby.RemovePlayer(
            Context.ConnectionId);

        _gameState.RemovePlayer(
            Context.ConnectionId);

        await Clients.All.SendAsync(
            "LobbyPlayers",
            _lobby.GetPlayers());

        await base.OnDisconnectedAsync(exception);
    }
}