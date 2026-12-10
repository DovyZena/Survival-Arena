namespace MyGame.Damage;

public sealed class HealthDamageHandler : DamageHandler
{
    public override void Handle(DamageContext context)
    {
        context.Player.ApplyRawDamage(context.Amount);
        var sourceName = context.Source?.Type ?? "Unknown";
        context.Reason = $"Applied {context.Amount} damage from {sourceName}";
        Console.WriteLine($"[DamageChain] HealthDamageHandler -> {context.Reason} (Player {context.Player.Id}, Health={context.Player.GetHealth()})");
        base.Handle(context);
    }
}