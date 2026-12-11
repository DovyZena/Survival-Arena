
namespace MyGame;

public sealed class ShopFacade
{
    private readonly Shop _shop = new();
    private readonly Lobby _lobby;

    public ShopFacade(Lobby lobby) => _lobby = lobby;

    public Shop.ShopStatus GetStatus(int playerId)
    {
        Shop.ShopStatus? status = null;
        var skins = _shop.GetSkins();

        _lobby.ExecutePlayerCommand(playerId, player =>
        {
            status = new Shop.ShopStatus
            {
                Coins = player.Coins,
                EquippedSkin = player.Skin,
                CanUndo = player.User.CanUndo,
                Skins = skins.Select(item =>
                {
                    ISkin preview = _shop.GetSkinPreview(item.Key);
                    return new Shop.ShopSkinStatus
                    {
                        Name = preview.Name,
                        PreviewColor = preview.PreviewColor,
                        PreviewShape = preview.Shape,
                        PreviewIcon = preview.Icon,
                        Price = item.Value,
                        Purchased = player.User.OwnsSkin(item.Key),
                        Equipped = string.Equals(player.Skin, item.Key, StringComparison.OrdinalIgnoreCase)
                    };
                }).ToList()
            };
            return true;
        });

        return status ?? new Shop.ShopStatus();
    }

    public IReadOnlyList<Shop.ShopSkinStatus> GetAvailableSkins(int playerId) =>
        GetStatus(playerId).Skins;

    public bool Buy(int playerId, string skin)
    {
        Console.WriteLine($"[ShopFacade] Buy(player={playerId}, skin={skin})");
        if (!_shop.TryGetPrice(skin, out var price))
            return false;

        Console.WriteLine("[ShopFacade] creating BuySkinCommand");

        return _lobby.ExecutePlayerCommand(playerId, player =>
            player.User.ExecuteCommand(new BuySkinCommand(player.User, skin, price)));
    }

    public bool Equip(int playerId, string skin)
    {
        Console.WriteLine($"[ShopFacade] Equip(player={playerId}, skin={skin})");

        if (!_shop.IsAvailable(skin))
            return false;

        return _lobby.ExecutePlayerCommand(playerId, player =>
            player.User.ExecuteCommand(new EquipSkinCommand(player.User, skin)));
    }

    public bool UndoLastAction(int playerId)
    {
        Console.WriteLine($"[ShopFacade] UndoLastAction(player={playerId})");

        var result = _lobby.ExecutePlayerCommand(playerId, player => player.User.UndoLastCommand());

        Console.WriteLine($"[ShopFacade] Undo result: {result}");
        return result;
    }
}
