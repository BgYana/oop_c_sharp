using Itmo.ObjectOrientedProgramming.Lab3.Creatures;
using Itmo.ObjectOrientedProgramming.Lab3.PlayersTable;

namespace Itmo.ObjectOrientedProgramming.Lab3.BattleMechanics;

public class Battle
{
    private const int MaximumIterationsNumber = 100;

    private readonly Table _table1;
    private readonly Table _table2;

    public Battle(Table table1, Table table2)
    {
        _table1 = table1.Clone();
        _table2 = table2.Clone();
    }

    public BattleResult HaveBattle()
    {
        int iterationsNumber = 0;

        while (iterationsNumber < MaximumIterationsNumber)
        {
            ICreature? attacker;
            ICreature? attackTarget;
            if (iterationsNumber % 2 == 0)
            {
                attacker = _table1.GetRandomAttacker();
                attackTarget = _table2.GetRandomAttackTarget();
            }
            else
            {
                attacker = _table2.GetRandomAttacker();
                attackTarget = _table1.GetRandomAttackTarget();
            }

            if (attacker is null && attackTarget is null)
                return new BattleResult.Draw();

            if (attackTarget is null)
                return iterationsNumber % 2 == 0 ? new BattleResult.FirstPlayerVictory() : new BattleResult.SecondPlayerVictory();

            attacker?.CauseDamage(attackTarget);

            iterationsNumber++;
        }

        return new BattleResult.Draw();
    }
}