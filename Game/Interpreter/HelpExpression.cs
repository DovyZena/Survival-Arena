namespace MyGame.Interpreter;

public sealed class HelpExpression : ICommandExpression
{
    public string Interpret(Map context, string[] arguments, int playerId) =>
        "Commands: /spawn <Lazer|Bomb|Rocket> <intervalSeconds>; /Build <Static|Moving> <x> <y>; /give <SpeedBoost|Shield|Ghost>; /help";
}
