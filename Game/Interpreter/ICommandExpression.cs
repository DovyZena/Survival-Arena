namespace MyGame.Interpreter;

public interface ICommandExpression
{
    string Interpret(Map context, string[] arguments, int playerId);
}
