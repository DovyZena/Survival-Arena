public sealed class RocketEnemyFlyweight : EnemyFlyweight
{
    public string EffectType => "thruster";
    public string ParticleColor => "orangered";
    public int ParticleCount => 5;
}
