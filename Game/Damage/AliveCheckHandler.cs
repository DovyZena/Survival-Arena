namespace MyGame.Damage;

public sealed class AliveCheckHandler : DamageHandler
{
    public override void Handle(DamageContext context)
    {
        if (context.Amount <= 0 || !context.Player.IsAlive())
        {
            context.Blocked = true;
            context.Reason = "Player is already defeated or damage amount is invalid";
            Console.WriteLine($"[DamageChain] AliveCheckHandler -> blocked for Player {context.Player.Id}: {context.Reason}");
            return;
        }

        Console.WriteLine($"[DamageChain] AliveCheckHandler -> passed (Player {context.Player.Id}, Health={context.Player.GetHealth()})");
        base.Handle(context);
    }
}