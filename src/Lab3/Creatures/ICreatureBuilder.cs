using Itmo.ObjectOrientedProgramming.Lab3.Creatures.Configurations;
using Itmo.ObjectOrientedProgramming.Lab3.Modifiers;

namespace Itmo.ObjectOrientedProgramming.Lab3.Creatures;

public interface ICreatureBuilder
{
    ICreatureBuilder AddModifier(IModifierApplier modifierApplier);

    ICreature Build();

    ICreatureBuilder WithConfiguration(CreatureHealth health, CreatureAttack attack);
}

public interface ICreatureConfigurationSelector
{
    ICreatureBuilder WithConfiguration(CreatureHealth health, CreatureAttack attack);
}