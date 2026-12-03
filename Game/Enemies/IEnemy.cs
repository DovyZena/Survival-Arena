public interface IEnemy
{
    int Speed { get; set; }
    void Destroy();
    void attack();
    void move();
    void increaseSpeed();
}
