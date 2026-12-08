namespace MyGame.Iterators;

// Walks the values of a dictionary: copies the keys once, then reads values by key
public class DictionaryIterator<TKey, TValue> : IIterator<TValue> where TKey : notnull
{
    private readonly Dictionary<TKey, TValue> dictionary;
    private readonly List<TKey> keys;
    private int index;

    public DictionaryIterator(Dictionary<TKey, TValue> dictionary)
    {
        this.dictionary = dictionary;
        keys = new List<TKey>(dictionary.Keys);
    }

    public bool HasNext() => index < keys.Count;

    public TValue Next()
    {
        if (!HasNext())
            throw new InvalidOperationException("No more elements.");

        return dictionary[keys[index++]];
    }

    public void Reset() => index = 0;
}
