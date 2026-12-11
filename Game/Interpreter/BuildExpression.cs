namespace MyGame.Interpreter;

public sealed class BuildExpression : ICommandExpression
{
    public string Interpret(Map context, string[] arguments, int playerId)
    {
        if (arguments.Length != 3 || !float.TryParse(arguments[1], System.Globalization.NumberStyles.Float,
                System.Globalization.CultureInfo.InvariantCulture, out var x) ||
            !float.TryParse(arguments[2], System.Globalization.NumberStyles.Float,
                System.Globalization.CultureInfo.InvariantCulture, out var y))
            return "Usage: /Build <Static|Moving> <x> <y>";
        return context.BuildTestWall(arguments[0], x, y);
    }
}
