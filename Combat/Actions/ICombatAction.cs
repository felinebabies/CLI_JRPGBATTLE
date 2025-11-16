namespace CLI_JRPGBATTLE.Combat.Actions;

public interface ICombatAction
{
    string Name { get; }
    AttackType AttackType { get; }

    CombatResult Execute(BattleEntity user, BattleEntity target);
}

public sealed record CombatResult(string Description, int Damage, bool TargetDefeated);
