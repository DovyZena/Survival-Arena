namespace MyGame.Interpreter;

public sealed class SpawnExpression : ICommandExpression
{
    public string Interpret(Map context, string[] arguments, int playerId)
    {
        if (arguments.Length != 2 || !float.TryParse(arguments[1], System.Globalization.NumberStyles.Float,
                System.Globalization.CultureInfo.InvariantCulture, out var interval))
            return "Usage: /spawn <Lazer|Bomb|Rocket> <intervalSeconds>";
        return context.ConfigureEnemySpawn(arguments[0], interval);
    }
}
