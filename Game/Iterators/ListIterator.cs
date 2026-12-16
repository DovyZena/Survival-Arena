namespace MyGame.Iterators;

// Walks a list by index
public class ListIterator<T> : IIterator<T>
{
    private readonly IReadOnlyList<T> items;
    private int index;

    public ListIterator(IReadOnlyList<T> items)
    {
        this.items = items;
    }

    public bool HasNext() => index < items.Count;

    public T Next()
    {
        if (!HasNext())
            throw new InvalidOperationException("No more elements.");

        return items[index++];
    }

    public void Reset() => index = 0;
}
