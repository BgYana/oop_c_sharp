using Itmo.ObjectOrientedProgramming.Lab3.Creatures;

namespace Itmo.ObjectOrientedProgramming.Lab3.Modifiers.ModifiersImplementations;

public class MagicShield : CreatureModifierBase
{
    private bool _isActive;

    public MagicShield(ICreature creature) : base(creature)
    {
        _isActive = true;
    }

    private MagicShield(ICreature creature, bool isActive) : base(creature)
    {
        _isActive = isActive;
    }

    public override ICreature Clone() => new MagicShield(Creature.Clone(), _isActive);

    public override void CauseDamage(ICreature target)
    {
        if (!_isActive)
        {
            base.CauseDamage(target);
        }

        _isActive = false;
    }
}