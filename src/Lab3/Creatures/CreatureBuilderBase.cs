using Itmo.ObjectOrientedProgramming.Lab3.Creatures.Configurations;
using Itmo.ObjectOrientedProgramming.Lab3.Modifiers;

namespace Itmo.ObjectOrientedProgramming.Lab3.Creatures;

public abstract class CreatureBuilderBase : ICreatureBuilder, ICreatureConfigurationSelector
{
    protected CreatureAttack? Attack { get; private set; }

    protected CreatureHealth? Health { get; private set; }

    protected IList<IModifierApplier> ModifiersAppliers { get; } = [];

    public ICreatureBuilder WithConfiguration(CreatureHealth health, CreatureAttack attack)
    {
        Attack = attack;
        Health = health;
        return this;
    }

    public ICreatureBuilder AddModifier(IModifierApplier modifierApplier)
    {
        ModifiersAppliers.Add(modifierApplier);
        return this;
    }

    public abstract ICreature Build();
}