namespace MyGame;

public interface GameMediator
{
    void Notify(GameColleague sender, string eventName);
}
