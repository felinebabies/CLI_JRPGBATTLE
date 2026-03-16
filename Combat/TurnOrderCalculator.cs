namespace CLI_JRPGBATTLE.Combat;

public static class TurnOrderCalculator
{
    public static IReadOnlyList<BattleEntity> DetermineOrder(IEnumerable<BattleEntity> entities)
    {
        return entities
            .Where(e => e.IsAlive)
            .OrderByDescending(e => e.Stats.Speed)
            .ThenBy(e => e.Name)
            .ToList();
    }
}
