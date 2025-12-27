using Itmo.ObjectOrientedProgramming.Lab3.Creatures.Configurations;
using Itmo.ObjectOrientedProgramming.Lab3.Creatures.CreaturesImplementations;

namespace Itmo.ObjectOrientedProgramming.Lab3.Creatures.Factories;

public class ImmortalHorrorBuilderFactory : ICreatureBuilderFactory
{
    private const int DefaultAttack = 4;
    private const int DefaultHealth = 4;

    private CreatureAttack Attack { get; init; } = new CreatureAttack(DefaultAttack);

    private CreatureHealth Health { get; init; } = new CreatureHealth(DefaultHealth);

    public ICreatureBuilder Create()
    {
        return ImmortalHorror.GetBuilder()
            .WithAttack(Attack)
            .WithHealth(Health);
    }
}