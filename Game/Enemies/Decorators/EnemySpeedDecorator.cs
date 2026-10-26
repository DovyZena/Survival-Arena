public class EnemySpeedDecorator : BaseEnemyDecorator
{
    public int AdditionalSpeedIncreases { get; }

    public EnemySpeedDecorator(IEnemy enemy, int additionalSpeedIncreases = 1) : base(enemy)
    {
        AdditionalSpeedIncreases = Math.Max(0, additionalSpeedIncreases);
    }

    public override void increaseSpeed()
    {
        //Bonus speed logic
    }
}
