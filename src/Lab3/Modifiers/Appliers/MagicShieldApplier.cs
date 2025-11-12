using Itmo.ObjectOrientedProgramming.Lab3.Creatures;
using Itmo.ObjectOrientedProgramming.Lab3.Modifiers.ModifiersImplementations;

namespace Itmo.ObjectOrientedProgramming.Lab3.Modifiers.Appliers;

public class MagicShieldApplier : IModifierApplier
{
    public ICreature Apply(ICreature creature)
    {
        return new MagicShield(creature);
    }
}