using Itmo.ObjectOrientedProgramming.Lab3.Creatures.Configurations;
using Itmo.ObjectOrientedProgramming.Lab3.Creatures.CreaturesImplementations;
using Itmo.ObjectOrientedProgramming.Lab3.Modifiers.Appliers;

namespace Itmo.ObjectOrientedProgramming.Lab3.Creatures.Factories;

public class AmuletMasterBuilderFactory : ICreatureBuilderFactory
{
    private const int DefaultAttack = 5;
    private const int DefaultHealth = 2;

    private CreatureAttack Attack { get; init; } = new CreatureAttack(DefaultAttack);

    private CreatureHealth Health { get; init; } = new CreatureHealth(DefaultHealth);

    public ICreatureBuilder Create()
    {
        return AmuletMaster.GetBuilder()
            .WithAttack(Attack)
            .WithHealth(Health)
            .AddModifier(new MagicShieldApplier())
            .AddModifier(new AttackSkillApplier());
    }
}