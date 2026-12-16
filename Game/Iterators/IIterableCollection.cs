namespace MyGame.Iterators;

// Aggregate: a collection that can give out an iterator over itself
public interface IIterableCollection<T>
{
    IIterator<T> CreateIterator();
}
