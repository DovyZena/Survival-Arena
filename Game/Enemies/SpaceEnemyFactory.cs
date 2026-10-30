public class SpaceEnemyFactory : EnemyFactory
{
    public Enemy CreateEnemy(string type, int x, int y, int speed, double param1 = 0, double param2 = 0)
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
           return new SpaceLazer(x, y, speed, param1, param2, "purple");
       }
       else
       {
           throw new ArgumentException("Invalid enemy type");
       }
    }
}
