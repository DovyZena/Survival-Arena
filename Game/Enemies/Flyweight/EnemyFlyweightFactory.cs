public static class EnemyFlyweightFactory
{
    private static readonly EnemyFlyweight Bomb = new BombEnemyFlyweight();
    private static readonly EnemyFlyweight Laser = new LaserEnemyFlyweight();
    private static readonly EnemyFlyweight Rocket = new RocketEnemyFlyweight();

    public static EnemyFlyweight GetFlyweight(string enemyType) => enemyType switch
    {
        "Bomb" or "SpaceBomb" => Bomb,
        "Lazer" or "SpaceLazer" => Laser,
        "Rocket" or "SpaceRocket" => Rocket,
        _ => throw new ArgumentOutOfRangeException(nameof(enemyType), enemyType, "Unknown enemy type")
    };
}
