namespace MyGame.Interpreter;

public sealed class GiveExpression : ICommandExpression
{
    public string Interpret(Map context, string[] arguments, int playerId) => arguments.Length == 1
        ? context.GiveAbility(arguments[0], playerId)
        : "Usage: /give <SpeedBoost|Shield|Ghost>";
}
