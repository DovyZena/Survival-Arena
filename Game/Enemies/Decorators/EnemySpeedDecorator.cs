public class EnemySpeedDecorator : BaseEnemyDecorator
{
    public int AdditionalSpeedIncreases { get; }

    public EnemySpeedDecorator(IEnemy enemy, int additionalSpeedIncreases = 1) : base(enemy)
    {
        AdditionalSpeedIncreases = Math.Max(0, additionalSpeedIncreases);
    }

    public override void increaseSpeed()
    {
        for (var i = 0; i < AdditionalSpeedIncreases; i++)
        {
            enemy.increaseSpeed();

            if (enemy is EnemySpeedDecorator)
            {
                var previousSpeed = Speed;
                Speed++;
                Console.WriteLine($"[Decorator] {GetType().Name} increased speed {previousSpeed} -> {Speed}");
            }
            else
            {
                Console.WriteLine($"[Decorator] {GetType().Name} increased speed {Speed - 1} -> {Speed}");
            }
        }
    }
}
