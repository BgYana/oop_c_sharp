using Itmo.ObjectOrientedProgramming.Lab3.Creatures;
using Itmo.ObjectOrientedProgramming.Lab3.Creatures.Configurations;

namespace Itmo.ObjectOrientedProgramming.Lab3.Spells;

public class MagicMirror : ISpell
{
    public ICreature Apply(ICreature creature)
    {
        int originHealthValue = creature.Health.Value;
        int originAttackValue = creature.Health.Value;

        return creature.ChangeHealth(new CreatureHealth(originAttackValue)).ChangeAttack(new CreatureAttack(originHealthValue));
    }
}