//namespace MyGame;

//public sealed class Shop
//{
//    private static readonly IReadOnlyDictionary<string, int> Skins =
//        new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase)
//        {
//            ["Yellow"] = 25,
//            ["Purple"] = 50,
//            ["Black"] = 75
//        };

//    private readonly Lobby _lobby;

//    public Shop(Lobby lobby) => _lobby = lobby;

//    public ShopStatus GetStatus(int playerId)
//    {
//        ShopStatus? status = null;
//        _lobby.ExecutePlayerCommand(playerId, player =>
//        {
//            status = new ShopStatus
//            {
//                Coins = player.Coins,
//                EquippedSkin = player.Skin,
//                CanUndo = player.User.CanUndo,
//                Skins = Skins.Select(item => new ShopSkinStatus
//                {
//                    Name = item.Key,
//                    Price = item.Value,
//                    Purchased = player.User.OwnsSkin(item.Key),
//                    Equipped = string.Equals(player.Skin, item.Key, StringComparison.OrdinalIgnoreCase)
//                }).ToList()
//            };
//            return true;
//        });

//        return status ?? new ShopStatus();
//    }

//    public bool BuySkin(int playerId, string skin)
//    {
//        if (!Skins.TryGetValue(skin, out var price)) return false;
//        return _lobby.ExecutePlayerCommand(playerId, player =>
//            player.User.ExecuteCommand(new BuySkinCommand(player.User, skin, price)));
//    }

//    public bool EquipSkin(int playerId, string skin)
//    {
//        if (!Skins.ContainsKey(skin)) return false;
//        return _lobby.ExecutePlayerCommand(playerId, player =>
//            player.User.ExecuteCommand(new EquipSkinCommand(player.User, skin)));
//    }

//    public bool UndoLastAction(int playerId) =>
//        _lobby.ExecutePlayerCommand(playerId, player => player.User.UndoLastCommand());

//    public sealed class ShopStatus
//    {
//        public int Coins { get; set; }
//        public string EquippedSkin { get; set; } = "Blue";
//        public bool CanUndo { get; set; }
//        public List<ShopSkinStatus> Skins { get; set; } = new();
//    }

//    public sealed class ShopSkinStatus
//    {
//        public string Name { get; set; } = "";
//        public int Price { get; set; }
//        public bool Purchased { get; set; }
//        public bool Equipped { get; set; }
//    }
//}

namespace MyGame;

public sealed class Shop
{
    private static readonly IReadOnlyDictionary<string, int> Skins =
        new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase)
        {
            ["Yellow"] = 25,
            ["Purple"] = 50,
            ["Black"] = 75,
            ["Crown"] = 100,
            ["Smile"] = 80,
            ["Sad Face"] = 80,
            ["Star"] = 90,
            ["Heart"] = 90,
            ["Ghost"] = 110
        };

    public IReadOnlyDictionary<string, int> GetSkins() => Skins;

    public ISkin GetSkinPreview(string skin) =>
        Skins.ContainsKey(skin)
            ? new SkinProxy(skin)
            : throw new ArgumentException($"Unknown skin '{skin}'.", nameof(skin));

    public bool IsAvailable(string skin) => Skins.ContainsKey(skin);

    public bool TryGetPrice(string skin, out int price) => Skins.TryGetValue(skin, out price);

    public sealed class ShopStatus
    {
        public int Coins { get; set; }
        public string EquippedSkin { get; set; } = "Blue";
        public bool CanUndo { get; set; }
        public List<ShopSkinStatus> Skins { get; set; } = new();
    }

    public sealed class ShopSkinStatus
    {
        public string Name { get; set; } = "";
        public string PreviewColor { get; set; } = "";
        public string PreviewShape { get; set; } = "square";
        public string PreviewIcon { get; set; } = "";
        public int Price { get; set; }
        public bool Purchased { get; set; }
        public bool Equipped { get; set; }
    }
}
