public class SpaceEnemyFactory : EnemyFactory
{
    public override Enemy CreateBomb(int x, int y, int speed, double radius, double fuseTime)
        => new SpaceBomb(x, y, speed, radius, fuseTime);

    public override Enemy CreateRocket(int x, int y, int speed, double width, double height)
        => new SpaceRocket(x, y, speed, width, height);

    public override Enemy CreateLazer(int x, int y, int speed, double width, double length)
        => new SpaceLazer(x, y, speed, width, length, "purple");
}
