using Itmo.ObjectOrientedProgramming.Lab3.Creatures.Configurations;
using Itmo.ObjectOrientedProgramming.Lab3.Modifiers;

namespace Itmo.ObjectOrientedProgramming.Lab3.Creatures;

public abstract class CreatureBuilderBase : ICreatureBuilder, ICreatureAttackSelector, ICreatureHealthSelector
{
    protected CreatureAttack? Attack { get; private set; }

    protected CreatureHealth? Health { get; private set; }

    private IList<IModifierApplier> ModifiersAppliers { get; } = [];

    public ICreatureBuilder AddModifier(IModifierApplier modifierApplier)
    {
        ModifiersAppliers.Add(modifierApplier);
        return this;
    }

    public abstract ICreature Build();

    public ICreatureBuilder WithHealth(CreatureHealth health)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(health.Value);
        Health = health;
        return this;
    }

    public ICreatureBuilder WithAttack(CreatureAttack attack)
    {
        Attack = attack;
        return this;
    }

    ICreatureHealthSelector ICreatureAttackSelector.WithAttack(CreatureAttack attack)
    {
        WithAttack(attack);
        return this;
    }

    protected ICreature ApplyModifiers(ICreature creature)
    {
        return ModifiersAppliers.Aggregate(creature, (current, modifierApplier) => modifierApplier.Apply(current));
    }
}