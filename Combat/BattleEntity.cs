using CLI_JRPGBATTLE.Combat.Actions;

namespace CLI_JRPGBATTLE.Combat;

/// <summary>
/// Object oriented representation of an actor in combat.
/// </summary>
public class BattleEntity
{
    private readonly List<ICombatAction> _actions = new();

    public BattleEntity(string name, Stats stats)
    {
        Name = name;
        Stats = stats;
        CurrentHitPoints = stats.MaxHitPoints;
    }

    public string Name { get; }
    public Stats Stats { get; }
    public int CurrentHitPoints { get; private set; }
    public IReadOnlyCollection<ICombatAction> Actions => _actions.AsReadOnly();

    public bool IsAlive => CurrentHitPoints > 0;

    public void AddAction(ICombatAction action)
    {
        if (!_actions.Contains(action))
        {
            _actions.Add(action);
        }
    }

    public void TakeDamage(int amount)
    {
        CurrentHitPoints = Math.Max(0, CurrentHitPoints - Math.Max(0, amount));
    }

    public void Heal(int amount)
    {
        CurrentHitPoints = Math.Min(Stats.MaxHitPoints, CurrentHitPoints + Math.Max(0, amount));
    }

    public ICombatAction ChooseAction() => _actions.FirstOrDefault() ?? new AttackAction("Basic Attack", AttackType.Physical);

    public override string ToString() => $"{Name} HP:{CurrentHitPoints}/{Stats.MaxHitPoints}";
}
