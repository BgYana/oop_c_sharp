using Itmo.ObjectOrientedProgramming.Lab3.Creatures;

namespace Itmo.ObjectOrientedProgramming.Lab3.Modifiers.ModifiersImplementations;

public class AttackSkill : CreatureModifierBase
{
    public AttackSkill(ICreature creature) : base(creature) { }

    public override ICreature Clone() => new AttackSkill(Creature.Clone());

    public override void CauseDamage(ICreature target)
    {
        Creature.CauseDamage(target);
        if (target.IsAlive())
        {
            Creature.CauseDamage(target);
        }
    }
}