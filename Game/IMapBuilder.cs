namespace MyGame;

public interface IMapBuilder
{
    void BuildMap(int width, int height);
    void BuildWalls();
    Map GetMap();
}
