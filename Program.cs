using CLI_JRPGBATTLE.Combat;
using CLI_JRPGBATTLE.Combat.Actions;

var hero = new BattleEntity("Warrior", new Stats(maxHitPoints: 120, physicalAttack: 30, physicalDefense: 20, magicAttack: 10, magicDefense: 12, speed: 15));
hero.AddAction(new AttackAction("Slash", AttackType.Physical));

var mage = new BattleEntity("Mage", new Stats(maxHitPoints: 80, physicalAttack: 12, physicalDefense: 10, magicAttack: 35, magicDefense: 22, speed: 18));
mage.AddAction(new AttackAction("Fire Bolt", AttackType.Magical));

var goblin = new BattleEntity("Goblin", new Stats(maxHitPoints: 90, physicalAttack: 24, physicalDefense: 16, magicAttack: 8, magicDefense: 10, speed: 12));
goblin.AddAction(new AttackAction("Club", AttackType.Physical));

var orc = new BattleEntity("Orc", new Stats(maxHitPoints: 150, physicalAttack: 28, physicalDefense: 25, magicAttack: 5, magicDefense: 8, speed: 10));
orc.AddAction(new AttackAction("Smash", AttackType.Physical));

var battle = new BattleSystem(new[] { hero, mage }, new[] { goblin, orc });

var turn = 1;
while (!battle.BattleEnded && turn <= 10)
{
    Console.WriteLine($"--- Turn {turn} ---");
    Console.WriteLine(battle.ExecuteTurn());
    Console.WriteLine(battle.GetStatus());
    Console.WriteLine();
    turn++;
}

Console.WriteLine(battle.BattleEnded ? "Battle finished." : "Battle inconclusive after 10 turns.");
