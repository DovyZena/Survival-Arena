public interface IPrototype
{
    Enemy Clone();

    Enemy DeepClone() => Clone();
    Enemy ShallowClone() => Clone();
}
