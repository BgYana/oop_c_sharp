using Itmo.ObjectOrientedProgramming.Lab3.Creatures;
using Itmo.ObjectOrientedProgramming.Lab3.Creatures.Configurations;

namespace Itmo.ObjectOrientedProgramming.Lab3.Spells;

public class EndurancePotion : ISpell
{
    private const int Boost = 5;

    public ICreature Apply(ICreature creature)
    {
        int originHealthValue = creature.Health.Value;

        return creature.CLoneWithConfigurations(new CreatureHealth(originHealthValue + Boost), creature.Attack);
    }
}