using Itmo.ObjectOrientedProgramming.Lab3.Creatures;
using Itmo.ObjectOrientedProgramming.Lab3.Modifiers.ModifiersImplementations;

namespace Itmo.ObjectOrientedProgramming.Lab3.Modifiers.Appliers;

public class AttackSkillApplier : IModifierApplier
{
    public ICreature Apply(ICreature creature)
    {
        return new AttackSkill(creature);
    }
}