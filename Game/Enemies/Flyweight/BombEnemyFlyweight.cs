public sealed class BombEnemyFlyweight : EnemyFlyweight
{
    public string EffectType => "explosion";
    public string ParticleColor => "orange";
    public int ParticleCount => 12;
}
