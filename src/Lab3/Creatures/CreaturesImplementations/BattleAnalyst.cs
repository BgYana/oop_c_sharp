using Itmo.ObjectOrientedProgramming.Lab3.Creatures.Configurations;

namespace Itmo.ObjectOrientedProgramming.Lab3.Creatures.CreaturesImplementations;

public class BattleAnalyst : CreatureBase
{
    private const int DamageBoost = 2;

    private BattleAnalyst(CreatureHealth health, CreatureAttack attack) : base(health, attack) { }

    private BattleAnalyst(BattleAnalyst other) : base(other) { }

    public static ICreatureConfigurationSelector GetBuilder() => new BattleAnalystBuilder();

    public override BattleAnalyst Clone()
    {
        return new BattleAnalyst(this);
    }

    public override ICreature CLoneWithConfigurations(CreatureHealth health, CreatureAttack attack)
    {
        return new BattleAnalyst(health, attack);
    }

    public override void CauseDamage(ICreature? other)
    {
        Attack = new CreatureAttack(Attack.Value + DamageBoost);
        base.CauseDamage(other);
    }

    private class BattleAnalystBuilder : CreatureBuilderBase
    {
        public override ICreature Build()
        {
            ICreature battleAnalyst = new BattleAnalyst(
                Health ?? throw new InvalidOperationException(),
                Attack ?? throw new InvalidOperationException());

            return ModifiersAppliers.Aggregate(battleAnalyst, (current, modifierApplier) => modifierApplier.Apply(current));
        }
    }
}