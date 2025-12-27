using Itmo.ObjectOrientedProgramming.Lab3.Creatures;
using Itmo.ObjectOrientedProgramming.Lab3.Modifiers.ModifiersImplementations;

namespace Itmo.ObjectOrientedProgramming.Lab3.Spells;

public class AmuletProtection : ISpell
{
    public ICreature Apply(ICreature creature)
    {
        return new MagicShield(creature);
    }
}