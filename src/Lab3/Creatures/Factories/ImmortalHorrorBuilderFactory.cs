using Itmo.ObjectOrientedProgramming.Lab3.Creatures.Configurations;
using Itmo.ObjectOrientedProgramming.Lab3.Creatures.CreaturesImplementations;

namespace Itmo.ObjectOrientedProgramming.Lab3.Creatures.Factories;

public class ImmortalHorrorBuilderFactory : ICreatureBuilderFactory
{
    public ICreatureBuilder GetBuilder()
    {
        return ImmortalHorror.GetBuilder().WithConfiguration(new CreatureHealth(4), new CreatureAttack(4));
    }
}