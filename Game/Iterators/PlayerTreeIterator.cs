namespace MyGame.Iterators;

// Walks the Composite tree depth first with a stack and returns only Player leaves
public class PlayerTreeIterator : IIterator<Player>
{
    private readonly PlayerGroup root;
    private readonly Stack<PlayerComponent> stack = new();
    private Player? nextPlayer;

    public PlayerTreeIterator(PlayerGroup root)
    {
        this.root = root;
        Reset();
    }

    public bool HasNext() => nextPlayer != null;

    public Player Next()
    {
        if (nextPlayer == null)
            throw new InvalidOperationException("No more elements.");

        var current = nextPlayer;
        FindNextPlayer();
        return current;
    }

    public void Reset()
    {
        stack.Clear();
        stack.Push(root);
        FindNextPlayer();
    }

    private void FindNextPlayer()
    {
        nextPlayer = null;

        while (stack.Count > 0)
        {
            var component = stack.Pop();

            if (component is Player player)
            {
                nextPlayer = player;
                return;
            }

            if (component is PlayerGroup group)
            {
                // push in reverse so children come out in their original order
                for (var i = group.Players.Count - 1; i >= 0; i--)
                    stack.Push(group.Players[i]);
            }
        }
    }
}
