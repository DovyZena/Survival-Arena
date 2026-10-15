namespace MyGame.Hubs;

using Microsoft.AspNetCore.SignalR;

public class GameHub : Hub
{
    private readonly GameState _gameState;
    private readonly Lobby _lobby;
    private readonly GameManager _gameManager;
    private readonly Shop _shop;

    public GameHub(GameState gameState)
    {
        _gameState = gameState;

        _lobby = Lobby.GetInstance();
        _shop = new Shop(_lobby);

        _gameManager = GameManager.GetInstance(_lobby, _gameState);
    }

    public async Task<int> Join(string sessionToken)
    {
        if (string.IsNullOrWhiteSpace(sessionToken) || sessionToken.Length > 100)
            return 0;

        int playerId =
            _lobby.AddPlayer(Context.ConnectionId, sessionToken);

        if (playerId == 0)
        {
            await Clients.Caller.SendAsync("LobbyFull");

            return 0;
        }

        await Clients.All.SendAsync("LobbyPlayers", _lobby.GetPlayers());

        return playerId;
    }

    public async Task SetName(string name)
    {
        var player = _lobby
            .GetPlayers()
            .FirstOrDefault(p =>
                p.ConnectionId == Context.ConnectionId);

        if (player == null)
            return;

        _lobby.SetPlayerName(player.Id, name);

        await Clients.All.SendAsync("LobbyPlayers", _lobby.GetPlayers());
    }

    public async Task SetReady(bool ready)
    {
        var player = _lobby
            .GetPlayers()
            .FirstOrDefault(p =>
                p.ConnectionId == Context.ConnectionId);

        if (player == null)
            return;

        _lobby.SetReady(player.Id, ready);

        await Clients.All.SendAsync( "LobbyPlayers", _lobby.GetPlayers());

        if (_lobby.IsReady())
        {
            bool started =
                _gameManager.StartGame();

            if (started)
            {
                await Clients.All.SendAsync("GameStarted");
            }
        }
    }

    public Shop.ShopStatus GetShopStatus()
    {
        var player = GetCurrentPlayer();
        return player == null ? new Shop.ShopStatus() : _shop.GetStatus(player.Id);
    }

    public async Task<Shop.ShopStatus> BuySkin(string skin)
    {
        var player = GetCurrentPlayer();
        if (player != null)
            _shop.BuySkin(player.Id, skin);

        await Clients.All.SendAsync("LobbyPlayers", _lobby.GetPlayers());
        return GetShopStatus();
    }

    public Shop.ShopStatus EquipSkin(string skin)
    {
        var player = GetCurrentPlayer();
        if (player != null)
            _shop.EquipSkin(player.Id, skin);
        return GetShopStatus();
    }

    public async Task<bool> UndoShopAction()
    {
        var player = GetCurrentPlayer();
        if (player == null || !_shop.UndoLastAction(player.Id))
            return false;

        await Clients.All.SendAsync("LobbyPlayers", _lobby.GetPlayers());
        return true;
    }

    private Player? GetCurrentPlayer() => _lobby.GetPlayers()
        .FirstOrDefault(p => p.ConnectionId == Context.ConnectionId);

    public Task SendInput(float vx, float vy)
    {
        _gameState.SetInput(Context.ConnectionId, vx, vy);

        return Task.CompletedTask;
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        var disconnectedConnectionId = Context.ConnectionId;
        await Task.Delay(TimeSpan.FromSeconds(30));

        bool removed = _lobby.RemovePlayer(disconnectedConnectionId);
        _gameState.RemovePlayer(disconnectedConnectionId);
        if (removed)
            await Clients.All.SendAsync("LobbyPlayers", _lobby.GetPlayers());

        await base.OnDisconnectedAsync(exception);
    }
}
