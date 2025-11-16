namespace CLI_JRPGBATTLE.Combat;

/// <summary>
/// Represents the raw parameters that influence battle calculations.
/// </summary>
public sealed class Stats
{
    public Stats(int maxHitPoints, int physicalAttack, int physicalDefense, int magicAttack, int magicDefense, int speed)
    {
        MaxHitPoints = maxHitPoints;
        PhysicalAttack = physicalAttack;
        PhysicalDefense = physicalDefense;
        MagicAttack = magicAttack;
        MagicDefense = magicDefense;
        Speed = speed;
    }

    public int MaxHitPoints { get; }
    public int PhysicalAttack { get; }
    public int PhysicalDefense { get; }
    public int MagicAttack { get; }
    public int MagicDefense { get; }
    public int Speed { get; }

    public Stats WithHitPoints(int hitPoints) => new(hitPoints, PhysicalAttack, PhysicalDefense, MagicAttack, MagicDefense, Speed);

    public Stats WithPhysicalPower(int attack, int defense) => new(MaxHitPoints, attack, defense, MagicAttack, MagicDefense, Speed);

    public Stats WithMagicalPower(int attack, int defense) => new(MaxHitPoints, PhysicalAttack, PhysicalDefense, attack, defense, Speed);

    public Stats WithSpeed(int speed) => new(MaxHitPoints, PhysicalAttack, PhysicalDefense, MagicAttack, MagicDefense, speed);
}
