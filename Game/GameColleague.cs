namespace MyGame;

public interface GameColleague
{
    void SetMediator(GameMediator mediator);
    GameMediator? GetMediator();
}
