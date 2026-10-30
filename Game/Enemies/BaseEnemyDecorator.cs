public class BaseEnemyDecorator : IEnemy
{
    protected IEnemy enemy;
    public int Speed
    {
        get => enemy.Speed;
        set => enemy.Speed = value;
    }

    public BaseEnemyDecorator(IEnemy enemy)
    {
        this.enemy = enemy;
    }

    public virtual void Destroy()
    {
        enemy.Destroy();
    }

    public virtual void attack()
    {
        enemy.attack();
    }

    public virtual void move()
    {
        enemy.move();
    }

    public virtual void increaseSpeed()
    {
        enemy.increaseSpeed();
    }
}
