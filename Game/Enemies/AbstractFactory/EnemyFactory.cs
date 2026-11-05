public abstract class EnemyFactory
{
    public abstract Enemy CreateBomb(int x, int y, int speed, double radius, double fuseTime);
    public abstract Enemy CreateRocket(int x, int y, int speed, double width, double height);
    public abstract Enemy CreateLazer(int x, int y, int speed, double width, double length);
}
