using Itmo.ObjectOrientedProgramming.Lab3.Creatures.Configurations;

namespace Itmo.ObjectOrientedProgramming.Lab3.Creatures;

public interface ICreature
{
    CreatureHealth Health { get; }

    CreatureAttack Attack { get; }

    bool IsAlive();

    bool CanAttack();

    void CauseDamage(ICreature other);

    void GetDamage(ICreature other);

    bool EqualsTypesAndConfigurations(ICreature? other);

    ICreature Clone();

    ICreature CLoneWithConfigurations(CreatureHealth health, CreatureAttack attack);
}