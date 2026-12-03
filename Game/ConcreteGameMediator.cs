namespace MyGame;

public sealed class ConcreteGameMediator : GameMediator
{
    public Player? Player { get; private set; }
    public Lobby? Lobby { get; private set; }
    public Scoreboard? Scoreboard { get; private set; }

    public void SetPlayer(Player player)
    {
        Player = player;
        player.SetMediator(this);
    }

    public void SetLobby(Lobby lobby)
    {
        Lobby = lobby;
        lobby.SetMediator(this);
    }

    public void SetScoreboard(Scoreboard scoreboard)
    {
        Scoreboard = scoreboard;
        scoreboard.SetMediator(this);
    }

    public void Notify(GameColleague sender, string eventName)
    {
        switch (eventName)
        {
            case "PlayerDied" when sender is Player player && Scoreboard != null:
                Player = player;
                Scoreboard.IncreaseScore(player.Id, player.Name, player.SurvivalTimeSeconds);
                break;

            case "ScoreUpdated" when sender is Scoreboard scoreboard && Lobby != null:
                Lobby.SetPreviousGameStats(scoreboard.GetLeaderboard());
                break;

            case "GameEnded" when Lobby != null && Scoreboard != null:
                Lobby.SetPreviousGameStats(Scoreboard.GetLeaderboard());
                break;
        }
    }
}
