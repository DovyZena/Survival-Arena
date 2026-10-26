public class EnemyFactory
{
    public static DefaultEnemyFactory CreateDefaultEnemy()
    {
        return new DefaultEnemyFactory();
    }

    public static SpaceEnemyFactory CreateSpaceEnemy()
    {
        return new SpaceEnemyFactory();
    }
}