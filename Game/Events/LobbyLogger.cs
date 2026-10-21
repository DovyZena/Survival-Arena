namespace MyGame.Events;

public class LobbyLogger : ILobbyObserver
{
	public Task OnLobbyChangedAsync(LobbyChange change, IReadOnlyList<Player> players)
	{
		var ready = players.Count(p => p.Ready);
		Console.WriteLine($"[Lobby] {change}: {players.Count} žaidėjai, pasiruošę {ready}");
		return Task.CompletedTask;
	}
}
