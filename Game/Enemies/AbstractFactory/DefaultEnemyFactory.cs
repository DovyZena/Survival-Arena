public class DefaultEnemyFactory : EnemyFactory
{
    public override Enemy CreateBomb(int x, int y, int speed, double radius, double fuseTime)
        => new Bomb(x, y, speed, radius, fuseTime);

    public override Enemy CreateRocket(int x, int y, int speed, double width, double height)
        => new Rocket(x, y, speed, width, height);

    public override Enemy CreateLazer(int x, int y, int speed, double width, double length)
        => new Lazer(x, y, speed, width, length, "red");
}
