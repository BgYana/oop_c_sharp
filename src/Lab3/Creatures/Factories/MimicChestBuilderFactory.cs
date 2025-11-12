using Itmo.ObjectOrientedProgramming.Lab3.Creatures.Configurations;
using Itmo.ObjectOrientedProgramming.Lab3.Creatures.CreaturesImplementations;

namespace Itmo.ObjectOrientedProgramming.Lab3.Creatures.Factories;

public class MimicChestBuilderFactory : ICreatureBuilderFactory
{
    public ICreatureBuilder GetBuilder()
    {
        return MimicChest.GetBuilder().WithConfiguration(new CreatureHealth(1), new CreatureAttack(1));
    }
}