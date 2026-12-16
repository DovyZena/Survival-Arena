namespace MyGame.Damage;

public sealed class GhostImmunityHandler : DamageHandler
{
    public override void Handle(DamageContext context)
    {
        if (context.Player.CanPassWalls)
        {
            context.Blocked = true;
            context.Reason = "Blocked by GhostAbility";
            Console.WriteLine($"[DamageChain] GhostImmunityHandler -> blocked for Player {context.Player.Id}: {context.Reason}");
            return;
        }

        Console.WriteLine($"[DamageChain] GhostImmunityHandler -> passed (Player {context.Player.Id})");
        base.Handle(context);
    }
}