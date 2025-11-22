using Itmo.ObjectOrientedProgramming.Lab3.Creatures.Configurations;
using Itmo.ObjectOrientedProgramming.Lab3.Modifiers;

namespace Itmo.ObjectOrientedProgramming.Lab3.Creatures;

public interface ICreatureBuilder
{
    ICreatureBuilder WithHealth(CreatureHealth health);

    ICreatureBuilder WithAttack(CreatureAttack attack);

    ICreatureBuilder AddModifier(IModifierApplier modifierApplier);

    ICreature Build();
}

public interface ICreatureHealthSelector
{
    ICreatureBuilder WithHealth(CreatureHealth health);
}

public interface ICreatureAttackSelector
{
    ICreatureHealthSelector WithAttack(CreatureAttack attack);
}
