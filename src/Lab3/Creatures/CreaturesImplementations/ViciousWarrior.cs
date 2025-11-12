using Itmo.ObjectOrientedProgramming.Lab3.Creatures.Configurations;

namespace Itmo.ObjectOrientedProgramming.Lab3.Creatures.CreaturesImplementations;

public class ViciousWarrior : CreatureBase
{
    private const int DamageBoost = 2;

    private ViciousWarrior(CreatureHealth health, CreatureAttack attack) : base(health, attack) { }

    private ViciousWarrior(ViciousWarrior other) : base(other) { }

    public static ICreatureConfigurationSelector GetBuilder() => new ViciousWarriorBuilder();

    public override ICreature Clone()
    {
        return new ViciousWarrior(this);
    }

    public override ICreature CLoneWithConfigurations(CreatureHealth health, CreatureAttack attack)
    {
        return new ViciousWarrior(health, attack);
    }

    public override void GetDamage(ICreature? other)
    {
        base.GetDamage(other);
        if (IsAlive())
        {
            Attack = new CreatureAttack(DamageBoost * Attack.Value);
        }
    }

    private class ViciousWarriorBuilder : CreatureBuilderBase
    {
        public override ICreature Build()
        {
            ICreature viciousWarrior = new ViciousWarrior(
                Health ?? throw new InvalidOperationException(),
                Attack ?? throw new InvalidOperationException());

            return ModifiersAppliers.Aggregate(viciousWarrior, (current, modifierApplier) => modifierApplier.Apply(current));
        }
    }
}