namespace MyGame.Damage;

public sealed class ShieldAbsorbHandler : DamageHandler
{
    public override void Handle(DamageContext context)
    {
        if (context.Player.ShieldHits > 0)
        {
            context.Player.ShieldHits--;
            context.Blocked = true;
            context.Reason = $"Absorbed by ShieldAbility (remaining shield hits: {context.Player.ShieldHits})";
            Console.WriteLine($"[DamageChain] ShieldAbsorbHandler -> blocked for Player {context.Player.Id}: {context.Reason}");
            return;
        }

        Console.WriteLine($"[DamageChain] ShieldAbsorbHandler -> passed (Player {context.Player.Id})");
        base.Handle(context);
    }
}