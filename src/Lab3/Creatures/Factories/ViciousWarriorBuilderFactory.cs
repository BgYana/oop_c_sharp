using Itmo.ObjectOrientedProgramming.Lab3.Creatures.Configurations;
using Itmo.ObjectOrientedProgramming.Lab3.Creatures.CreaturesImplementations;

namespace Itmo.ObjectOrientedProgramming.Lab3.Creatures.Factories;

public class ViciousWarriorBuilderFactory : ICreatureBuilderFactory
{
    public ICreatureBuilder GetBuilder()
    {
        return ViciousWarrior.GetBuilder().
            WithConfiguration(new CreatureHealth(6), new CreatureAttack(1));
    }
}