using Itmo.ObjectOrientedProgramming.Lab3.Creatures.Configurations;
using Itmo.ObjectOrientedProgramming.Lab3.Creatures.CreaturesImplementations;
using Itmo.ObjectOrientedProgramming.Lab3.Modifiers.Appliers;

namespace Itmo.ObjectOrientedProgramming.Lab3.Creatures.Factories;

public class AmuletMasterBuilderFactory : ICreatureBuilderFactory
{
    public ICreatureBuilder GetBuilder()
    {
        return AmuletMaster.GetBuilder().WithConfiguration(new CreatureHealth(2), new CreatureAttack(5))
            .AddModifier(new MagicShieldApplier()).AddModifier(new AttackSkillApplier());
    }
}