using Itmo.ObjectOrientedProgramming.Lab3.Creatures.Configurations;

namespace Itmo.ObjectOrientedProgramming.Lab3.Creatures;

public interface ICreature
{
    CreatureHealth Health { get; }

    CreatureAttack Attack { get; }

    bool IsAlive();

    bool CanAttack();

    void CauseDamage(ICreature target);

    void GetDamage(ICreature attacker);

    bool EqualsTypesAndConfigurations(ICreature? other);

    ICreature Clone();

    ICreature ChangeHealth(CreatureHealth newHealth);

    ICreature ChangeAttack(CreatureAttack newAttack);
}