namespace MyGame;

public sealed class Scoreboard : GameColleague
{
    private readonly object _lock = new();
    private readonly Dictionary<int, ScoreEntry> _scores = new();
    private GameMediator? _mediator;

    public void RegisterPlayer(int playerId, string playerName)
    {
        lock (_lock)
        {
            if (!_scores.ContainsKey(playerId))
            {
                _scores[playerId] = new ScoreEntry
                {
                    PlayerId = playerId,
                    PlayerName = playerName
                };
            }
        }
    }

    public void IncreaseScore(int playerId, string playerName, int amount)
    {
        lock (_lock)
        {
            if (!_scores.TryGetValue(playerId, out var entry))
                entry = new ScoreEntry { PlayerId = playerId, PlayerName = playerName };

            entry.PlayerName = playerName;
            entry.Score += Math.Max(0, amount);
            _scores[playerId] = entry;
        }

        _mediator?.Notify(this, "ScoreUpdated");
    }

    public int GetScore(int playerId)
    {
        lock (_lock)
            return _scores.TryGetValue(playerId, out var entry) ? entry.Score : 0;
    }

    public List<ScoreEntry> GetLeaderboard()
    {
        lock (_lock)
        {
            return _scores.Values
                .OrderByDescending(entry => entry.Score)
                .ThenBy(entry => entry.PlayerName)
                .Select(entry => new ScoreEntry
                {
                    PlayerId = entry.PlayerId,
                    PlayerName = entry.PlayerName,
                    Score = entry.Score
                })
                .ToList();
        }
    }

    public void Reset()
    {
        lock (_lock)
            _scores.Clear();
    }

    public void SetMediator(GameMediator mediator) => _mediator = mediator;

    public GameMediator? GetMediator() => _mediator;

    public sealed class ScoreEntry
    {
        public int PlayerId { get; set; }
        public string PlayerName { get; set; } = "";
        public int Score { get; set; }
    }
}
