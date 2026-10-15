namespace MyGame;

public sealed class Shop
{
    private static readonly IReadOnlyDictionary<string, int> Colors =
        new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase)
        {
            ["Yellow"] = 25,
            ["Purple"] = 50,
            ["Black"] = 75
        };

    private readonly Lobby _lobby;

    public Shop(Lobby lobby) => _lobby = lobby;

    public ShopStatus GetStatus(int playerId)
    {
        var player = _lobby.GetPlayers().FirstOrDefault(p => p.Id == playerId);
        if (player == null) return new ShopStatus();

        return new ShopStatus
        {
            Coins = player.Coins,
            EquippedColor = player.Color,
            Colors = Colors.Select(item => new ShopColorStatus
            {
                Name = item.Key,
                Price = item.Value,
                Equipped = string.Equals(player.Color, item.Key, StringComparison.OrdinalIgnoreCase)
            }).ToList()
        };
    }

    public bool BuyColor(int playerId, string color)
    {
        if (!Colors.TryGetValue(color, out var price)) return false;
        return _lobby.ExecutePlayerCommand(playerId, player => new BuyCommand(player, color, price).Execute());
    }

    public bool EquipColor(int playerId, string color)
    {
        if (!Colors.ContainsKey(color)) return false;
        return _lobby.ExecutePlayerCommand(playerId, player => new EquipCommand(player, color).Execute());
    }

    public sealed class ShopStatus
    {
        public int Coins { get; set; }
        public string EquippedColor { get; set; } = "Blue";
        public List<ShopColorStatus> Colors { get; set; } = new();
    }

    public sealed class ShopColorStatus
    {
        public string Name { get; set; } = "";
        public int Price { get; set; }
        public bool Equipped { get; set; }
    }
}
