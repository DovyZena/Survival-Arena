namespace MyGame;

public sealed class ShopMenu
{
    private readonly ShopFacade _facade;

    public ShopMenu(ShopFacade facade) => _facade = facade;

    public Shop.ShopStatus Show(int playerId)
    {
        Console.WriteLine($"[ShopMenu] Show(player={playerId})");
        return _facade.GetStatus(playerId);
    }

    public bool OnBuyClicked(int playerId, string skin)
    {
        Console.WriteLine($"[ShopMenu] OnBuyClicked(player={playerId}, skin={skin})");
        return _facade.Buy(playerId, skin);
    }

    public bool OnEquipClicked(int playerId, string skin)
    {
        Console.WriteLine($"[ShopMenu] OnEquipClicked(player={playerId}, skin={skin})");
        return _facade.Equip(playerId, skin);
    }

    public bool OnUndoClicked(int playerId)
    {
        Console.WriteLine($"[ShopMenu] OnUndoClicked(player={playerId})");
        return _facade.UndoLastAction(playerId);
    }
}