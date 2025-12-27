using Itmo.ObjectOrientedProgramming.Lab3.Creatures.Configurations;
using Itmo.ObjectOrientedProgramming.Lab3.Creatures.CreaturesImplementations;

namespace Itmo.ObjectOrientedProgramming.Lab3.Creatures.Factories;

public class ViciousWarriorBuilderFactory : ICreatureBuilderFactory
{
    private const int DefaultAttack = 1;
    private const int DefaultHealth = 6;

    private CreatureAttack Attack { get; init; } = new CreatureAttack(DefaultAttack);

    private CreatureHealth Health { get; init; } = new CreatureHealth(DefaultHealth);

    public ICreatureBuilder Create()
    {
        return ViciousWarrior.GetBuilder()
            .WithAttack(Attack)
            .WithHealth(Health);
    }
}