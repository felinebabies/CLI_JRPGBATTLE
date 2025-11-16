using System.Text;
using CLI_JRPGBATTLE.Combat.Actions;

namespace CLI_JRPGBATTLE.Combat;

public sealed class BattleSystem
{
    private readonly List<BattleEntity> _allies;
    private readonly List<BattleEntity> _enemies;

    public BattleSystem(IEnumerable<BattleEntity> allies, IEnumerable<BattleEntity> enemies)
    {
        _allies = allies.ToList();
        _enemies = enemies.ToList();
    }

    public bool BattleEnded => !_allies.Any(a => a.IsAlive) || !_enemies.Any(e => e.IsAlive);

    public string ExecuteTurn()
    {
        var builder = new StringBuilder();
        var participants = _allies.Concat(_enemies).ToList();
        var order = TurnOrderCalculator.DetermineOrder(participants);

        foreach (var entity in order)
        {
            if (!entity.IsAlive || BattleEnded)
            {
                continue;
            }

            var targetPool = _allies.Contains(entity) ? _enemies : _allies;
            var target = targetPool.FirstOrDefault(t => t.IsAlive);
            if (target is null)
            {
                break;
            }

            var action = entity.ChooseAction();
            var result = action.Execute(entity, target);
            builder.AppendLine(result.Description);

            if (result.TargetDefeated)
            {
                builder.AppendLine($"{target.Name} is defeated!");
            }
        }

        return builder.ToString();
    }

    public string GetStatus()
    {
        var alliesStatus = string.Join(", ", _allies.Select(a => a.ToString()));
        var enemiesStatus = string.Join(", ", _enemies.Select(e => e.ToString()));
        return $"Allies: {alliesStatus}\nEnemies: {enemiesStatus}";
    }
}
