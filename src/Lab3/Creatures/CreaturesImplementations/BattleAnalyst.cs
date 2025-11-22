using Itmo.ObjectOrientedProgramming.Lab3.Creatures.Configurations;

namespace Itmo.ObjectOrientedProgramming.Lab3.Creatures.CreaturesImplementations;

public class BattleAnalyst : CreatureBase
{
    private const int DamageBoost = 2;

    private BattleAnalyst(CreatureHealth health, CreatureAttack attack) : base(health, attack) { }

    private BattleAnalyst(BattleAnalyst other) : base(other) { }

    public static ICreatureAttackSelector GetBuilder() => new BattleAnalystBuilder();

    public override BattleAnalyst Clone()
    {
        return new BattleAnalyst(this);
    }

    public override void CauseDamage(ICreature target)
    {
        Attack = new CreatureAttack(Attack.Value + DamageBoost);
        base.CauseDamage(target);
    }

    private class BattleAnalystBuilder : CreatureBuilderBase
    {
        public override ICreature Build()
        {
            ICreature battleAnalyst = new BattleAnalyst(
                Health ?? throw new InvalidOperationException(),
                Attack ?? throw new InvalidOperationException());

            return ApplyModifiers(battleAnalyst);
        }
    }
}