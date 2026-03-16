namespace CLI_JRPGBATTLE.Combat.Actions;

public sealed class AttackAction : ICombatAction
{
    public AttackAction(string name, AttackType attackType)
    {
        Name = name;
        AttackType = attackType;
    }

    public string Name { get; }
    public AttackType AttackType { get; }

    public CombatResult Execute(BattleEntity user, BattleEntity target)
    {
        var offense = AttackType == AttackType.Physical ? user.Stats.PhysicalAttack : user.Stats.MagicAttack;
        var defense = AttackType == AttackType.Physical ? target.Stats.PhysicalDefense : target.Stats.MagicDefense;

        var speedModifier = Math.Clamp(user.Stats.Speed - target.Stats.Speed, -20, 20);
        var baseDamage = offense - (defense / 2);
        var damage = Math.Max(1, baseDamage + speedModifier / 5);

        target.TakeDamage(damage);
        var description = $"{user.Name} uses {Name} on {target.Name} for {damage} damage.";
        return new CombatResult(description, damage, !target.IsAlive);
    }
}
