using Itmo.ObjectOrientedProgramming.Lab3.Creatures;
using Itmo.ObjectOrientedProgramming.Lab3.Creatures.Configurations;

namespace Itmo.ObjectOrientedProgramming.Lab3.Modifiers.ModifiersImplementations;

public abstract class CreatureModifierBase : ICreature
{
    protected ICreature Creature { get; }

    protected CreatureModifierBase(ICreature creature)
    {
        Creature = creature;
    }

    public abstract ICreature Clone();

    public abstract ICreature CLoneWithConfigurations(CreatureHealth health, CreatureAttack attack);

    public bool EqualsTypesAndConfigurations(ICreature? other)
    {
        return other is not null && GetType() == other.GetType()
                                 && Creature.EqualsTypesAndConfigurations(((CreatureModifierBase)other).Creature);
    }

    public override int GetHashCode()
    {
        return Creature.GetHashCode();
    }

    public virtual CreatureHealth Health => Creature.Health;

    public virtual CreatureAttack Attack => Creature.Attack;

    public virtual bool IsAlive()
    {
        return Creature.IsAlive();
    }

    public virtual bool CanAttack()
    {
        return Creature.CanAttack();
    }

    public virtual void CauseDamage(ICreature other)
    {
        Creature.CauseDamage(other);
    }

    public virtual void GetDamage(ICreature other)
    {
        Creature.GetDamage(other);
    }
}