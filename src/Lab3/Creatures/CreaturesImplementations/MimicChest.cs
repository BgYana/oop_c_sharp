using Itmo.ObjectOrientedProgramming.Lab3.Creatures.Configurations;

namespace Itmo.ObjectOrientedProgramming.Lab3.Creatures.CreaturesImplementations;

public class MimicChest : CreatureBase
{
    private MimicChest(CreatureHealth health, CreatureAttack attack) : base(health, attack) { }

    private MimicChest(MimicChest other) : base(other) { }

    public static ICreatureConfigurationSelector GetBuilder() => new MimicChestBuilder();

    public override ICreature Clone()
    {
        return new MimicChest(this);
    }

    public override ICreature CLoneWithConfigurations(CreatureHealth health, CreatureAttack attack)
    {
        return new MimicChest(health, attack);
    }

    public override void CauseDamage(ICreature? other)
    {
        ArgumentNullException.ThrowIfNull(other);

        Attack = new CreatureAttack(int.Max(Attack.Value, other.Attack.Value));
        Health = new CreatureHealth(int.Max(Health.Value, other.Health.Value));

        base.CauseDamage(other);
    }

    private class MimicChestBuilder : CreatureBuilderBase
    {
        public override ICreature Build()
        {
            ICreature mimicChest = new MimicChest(
                Health ?? throw new InvalidOperationException(),
                Attack ?? throw new InvalidOperationException());

            return ModifiersAppliers.Aggregate(mimicChest, (current, modifierApplier) => modifierApplier.Apply(current));
        }
    }
}