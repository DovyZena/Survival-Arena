public class GameManager
{
    private static GameManager instance;

    private GameManager()
    {
    }

    public static GameManager GetInstance()
    {
        if (instance == null)
        {
        instance = new GameManager();
        }
        return instance;
    }

    public void StartGame()
    {
        throw new NotImplementedException();
    }

    public void EndGame()
    {
        throw new NotImplementedException();
    }

    public void RestartGame()
    {
        throw new NotImplementedException();
    }

    public void CreateMap()
    {
        throw new NotImplementedException();
    }
}