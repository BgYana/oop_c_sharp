using Itmo.ObjectOrientedProgramming.Lab3.Creatures;
using Itmo.ObjectOrientedProgramming.Lab3.Creatures.Configurations;

namespace Itmo.ObjectOrientedProgramming.Lab3.Modifiers.ModifiersImplementations;

public class MagicShield : CreatureModifierBase
{
    private bool _isActive;

    public MagicShield(ICreature creature) : base(creature)
    {
        _isActive = true;
    }

    public override ICreature Clone() => new MagicShield(Creature.Clone());

    public override ICreature CLoneWithConfigurations(CreatureHealth health, CreatureAttack attack)
    {
        return new MagicShield(Creature.CLoneWithConfigurations(health, attack));
    }

    public override void CauseDamage(ICreature other)
    {
        if (!_isActive)
        {
            base.CauseDamage(other);
        }

        _isActive = false;
    }
}