namespace MyGame;

public class WallGroup : IWallComponent
{
    private readonly List<IWallComponent> _children = new();

    public string Name { get; }
    public IReadOnlyList<IWallComponent> Children => _children.AsReadOnly();

    public WallGroup(string name)
    {
        Name = name;
    }

    public void Add(IWallComponent component)
    {
        if (!_children.Contains(component))
            _children.Add(component);
    }

    public bool Remove(IWallComponent component) => _children.Remove(component);

    private bool Contains(IWallComponent component) =>
        _children.Contains(component) ||
        _children.OfType<WallGroup>().Any(group => group.Contains(component));

    public void Update(float seconds)
    {
        foreach (var child in _children)
            child.Update(seconds);
    }

    public bool Intersects(float x, float y, float width, float height) =>
        _children.Any(child => child.Intersects(x, y, width, height));

    public void SetTheme(IWallTheme theme)
    {
        foreach (var child in _children)
            child.SetTheme(theme);

        Console.WriteLine($"[WallGroup] Applied theme '{theme.Color}' to group '{Name}' ({GetWalls().Count} walls)");
    }

    public List<Wall> GetWalls() =>
        _children.SelectMany(child => child.GetWalls()).ToList();
}