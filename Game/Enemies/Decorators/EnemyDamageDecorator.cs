public class EnemyDamageDecorator : BaseEnemyDecorator
{
    public int AdditionalDamage { get; }

    public EnemyDamageDecorator(IEnemy enemy, int additionalDamage = 1) : base(enemy)
    {
        AdditionalDamage = Math.Max(0, additionalDamage);
    }

    public override void attack()
    {
        //Bonus damage logic
    }
}
