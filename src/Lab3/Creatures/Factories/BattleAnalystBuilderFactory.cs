using Itmo.ObjectOrientedProgramming.Lab3.Creatures.Configurations;
using Itmo.ObjectOrientedProgramming.Lab3.Creatures.CreaturesImplementations;

namespace Itmo.ObjectOrientedProgramming.Lab3.Creatures.Factories;

public class BattleAnalystBuilderFactory : ICreatureBuilderFactory
{
    private const int DefaultAttack = 2;
    private const int DefaultHealth = 4;

    private CreatureAttack Attack { get; init; } = new CreatureAttack(DefaultAttack);

    private CreatureHealth Health { get; init; } = new CreatureHealth(DefaultHealth);

    public ICreatureBuilder Create()
    {
        return BattleAnalyst.GetBuilder()
            .WithAttack(Attack)
            .WithHealth(Health);
    }
}