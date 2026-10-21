namespace MyGame;

public class MapDirector
{
    public Map Construct(IMapBuilder builder, int width, int height)
    {
        builder.BuildMap(width, height);
        builder.BuildWalls();
        return builder.GetMap();
    }
}
