using Itmo.ObjectOrientedProgramming.Lab3.Creatures;
using Itmo.ObjectOrientedProgramming.Lab3.Creatures.Configurations;

namespace Itmo.ObjectOrientedProgramming.Lab3.Spells;

public class PowerPotion : ISpell
{
    private const int Boost = 5;

    public ICreature Apply(ICreature creature)
    {
        int originAttackValue = creature.Attack.Value;

        return creature.CLoneWithConfigurations(creature.Health, new CreatureAttack(originAttackValue + Boost));
    }
}