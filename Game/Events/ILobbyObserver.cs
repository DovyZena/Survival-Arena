namespace MyGame.Events;

public interface ILobbyObserver
{
	Task OnLobbyChangedAsync(LobbyChange change, IReadOnlyList<Player> players);
}
