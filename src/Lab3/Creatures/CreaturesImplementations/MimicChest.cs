using Itmo.ObjectOrientedProgramming.Lab3.Creatures.Configurations;

namespace Itmo.ObjectOrientedProgramming.Lab3.Creatures.CreaturesImplementations;

public class MimicChest : CreatureBase
{
    private MimicChest(CreatureHealth health, CreatureAttack attack) : base(health, attack) { }

    private MimicChest(MimicChest other) : base(other) { }

    public static ICreatureAttackSelector GetBuilder() => new MimicChestBuilder();

    public override ICreature Clone()
    {
        return new MimicChest(this);
    }

    public override void CauseDamage(ICreature target)
    {
        Attack = new CreatureAttack(int.Max(Attack.Value, target.Attack.Value));
        Health = new CreatureHealth(int.Max(Health.Value, target.Health.Value));

        base.CauseDamage(target);
    }

    private class MimicChestBuilder : CreatureBuilderBase
    {
        public override ICreature Build()
        {
            ICreature mimicChest = new MimicChest(
                Health ?? throw new InvalidOperationException(),
                Attack ?? throw new InvalidOperationException());

            return ApplyModifiers(mimicChest);
        }
    }
}