public class SpaceEnemyFactory : EnemyFactory
{
    public static Enemy CreateSpaceEnemy(string type, int x, int y, int speed, double param1, double param2)
    {  
       if (type == "Rocket")
       {
           return new SpaceRocket(x, y, speed, param1, param2);
       }
       else if (type == "Bomb")
       {
           return new SpaceBomb(x, y, speed, param1, param2);
       }
       else if (type == "Lazer")
       {
           return new SpaceLazer(x, y, speed, param1, param2, "red");
       }
       else
       {
           throw new ArgumentException("Invalid enemy type");
       }
    }
}
