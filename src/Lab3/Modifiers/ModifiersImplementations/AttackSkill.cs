using Itmo.ObjectOrientedProgramming.Lab3.Creatures;
using Itmo.ObjectOrientedProgramming.Lab3.Creatures.Configurations;

namespace Itmo.ObjectOrientedProgramming.Lab3.Modifiers.ModifiersImplementations;

public class AttackSkill : CreatureModifierBase
{
    private bool _isActive;

    public AttackSkill(ICreature creature) : base(creature)
    {
        _isActive = true;
    }

    public override ICreature Clone() => new AttackSkill(Creature.Clone());

    public override ICreature CLoneWithConfigurations(CreatureHealth health, CreatureAttack attack)
    {
        return new AttackSkill(Creature.CLoneWithConfigurations(health, attack));
    }

    public override void CauseDamage(ICreature other)
    {
        if (!_isActive)
        {
            Creature.CauseDamage(other);
        }

        Creature.CauseDamage(other);
        if (other.IsAlive())
        {
            Creature.CauseDamage(other);
        }

        _isActive = false;
    }
}