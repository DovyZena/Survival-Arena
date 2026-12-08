namespace MyGame.Iterators;

// Iterator: one common way to walk through any collection
public interface IIterator<T>
{
    bool HasNext();
    T Next();
    void Reset();
}
