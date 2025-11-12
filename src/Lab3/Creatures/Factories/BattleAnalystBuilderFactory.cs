using Itmo.ObjectOrientedProgramming.Lab3.Creatures.Configurations;
using Itmo.ObjectOrientedProgramming.Lab3.Creatures.CreaturesImplementations;

namespace Itmo.ObjectOrientedProgramming.Lab3.Creatures.Factories;

public class BattleAnalystBuilderFactory : ICreatureBuilderFactory
{
    public ICreatureBuilder GetBuilder()
    {
        return BattleAnalyst.GetBuilder().WithConfiguration(new CreatureHealth(4), new CreatureAttack(2));
    }
}