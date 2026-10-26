public class DefaultEnemyFactory : EnemyFactory
{
    public Enemy CreateEnemy(string type, int x, int y, int speed, double param1 = 0, double param2 = 0)
    {
        if (type == "Bomb")
        {
            return new Bomb(x, y, speed, param1, param2);
        }
        else if (type == "Rocket")
        {
            return new Rocket(x, y, speed, param1, param2);
        }
        else if (type == "Lazer")
        {
            return new Lazer(x, y, speed, param1, param2, "red");
        }
        else
        {
            throw new ArgumentException("Invalid enemy type");
        }
    }
}
