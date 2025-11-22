using Itmo.ObjectOrientedProgramming.Lab3.Creatures.Configurations;

namespace Itmo.ObjectOrientedProgramming.Lab3.Creatures.CreaturesImplementations;

public class AmuletMaster : CreatureBase
{
    private AmuletMaster(CreatureHealth health, CreatureAttack attack) : base(health, attack) { }

    private AmuletMaster(AmuletMaster other) : base(other) { }

    public static ICreatureAttackSelector GetBuilder() => new AmuletMasterBuilder();

    public override ICreature Clone()
    {
        return new AmuletMaster(this);
    }

    private class AmuletMasterBuilder : CreatureBuilderBase
    {
        public override ICreature Build()
        {
            ICreature amuletMaster = new AmuletMaster(
                Health ?? throw new InvalidOperationException(),
                Attack ?? throw new InvalidOperationException());

            return ApplyModifiers(amuletMaster);
        }
    }
}