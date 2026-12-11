namespace MyGame;

public sealed class Skin : ISkin
{
    private static readonly IReadOnlyDictionary<string, (string Color, string Shape, string Icon)> Designs =
        new Dictionary<string, (string, string, string)>(StringComparer.OrdinalIgnoreCase)
        {
            ["Yellow"] = ("#f1c40f", "square", ""),
            ["Purple"] = ("#8e44ad", "square", ""),
            ["Black"] = ("#292d36", "square", ""),
            ["Crown"] = ("#f39c12", "circle", "crown"),
            ["Smile"] = ("#2ecc71", "circle", "smile"),
            ["Sad Face"] = ("#3498db", "circle", "sad"),
            ["Star"] = ("#e74c3c", "star", ""),
            ["Heart"] = ("#e84393", "heart", ""),
            ["Ghost"] = ("#ecf0f1", "ghost", "")
        };

    public Skin(string name)
    {
        Name = name;
        if (!Designs.TryGetValue(name, out var design))
            design = (name, "square", "");
        PreviewColor = design.Color;
        Shape = design.Shape;
        Icon = design.Icon;
    }

    public string Name { get; }
    public string PreviewColor { get; }
    public string Shape { get; }
    public string Icon { get; }
}
