namespace MyGame;

public sealed class TestLabMapBuilder : IMapBuilder
{
    private Map? map;
    public void BuildMap(int width, int height) => map = new Map(width, height, isTestLab: true);
    public void BuildWalls() { }
    public Map GetMap() => map ?? throw new InvalidOperationException("BuildMap must be called before accessing the map.");
}
