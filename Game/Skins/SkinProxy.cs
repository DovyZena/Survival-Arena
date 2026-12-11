namespace MyGame;

public sealed class SkinProxy : ISkin
{
    private readonly string _name;
    private Skin? _skin;

    public SkinProxy(string name) => _name = name;

    private Skin RealSkin => _skin ??= new Skin(_name);

    public string Name => RealSkin.Name;
    public string PreviewColor => RealSkin.PreviewColor;
    public string Shape => RealSkin.Shape;
    public string Icon => RealSkin.Icon;
}
