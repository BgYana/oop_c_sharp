using Itmo.ObjectOrientedProgramming.Lab3.Creatures;
using Itmo.ObjectOrientedProgramming.Lab3.Creatures.Configurations;
using Itmo.ObjectOrientedProgramming.Lab3.Creatures.CreaturesImplementations;
using Itmo.ObjectOrientedProgramming.Lab3.Modifiers;
using Moq;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab3.Tests;

public class BuildCreaturesTests
{
    public static IEnumerable<object[]> CreatureBuilders => new[]
    {
        new object[] { (Func<ICreatureAttackSelector>)AmuletMaster.GetBuilder, nameof(AmuletMaster) },
        new object[] { (Func<ICreatureAttackSelector>)BattleAnalyst.GetBuilder, nameof(BattleAnalyst) },
        new object[] { (Func<ICreatureAttackSelector>)ImmortalHorror.GetBuilder, nameof(ImmortalHorror) },
        new object[] { (Func<ICreatureAttackSelector>)MimicChest.GetBuilder, nameof(MimicChest) },
        new object[] { (Func<ICreatureAttackSelector>)ViciousWarrior.GetBuilder, nameof(ViciousWarrior) },
    };

    [Theory]
    [MemberData(nameof(CreatureBuilders))]
    public void BuildCreatureWithConfigurationShouldCreateCorrectType(Func<ICreatureAttackSelector> getBuilder, string expectedTypeName)
    {
        // Arrange
        var health = new CreatureHealth(0);
        var attack = new CreatureAttack(0);

        // Act
        ICreature creature = getBuilder()
            .WithAttack(attack)
            .WithHealth(health)
            .Build();

        // Assert
        Assert.Equal(health, creature.Health);
        Assert.Equal(attack, creature.Attack);
        Assert.Equal(expectedTypeName, creature.GetType().Name);
    }

    [Theory]
    [MemberData(nameof(CreatureBuilders))]
    public void BuildCreatureWithModifiersShouldUseModifiers(Func<ICreatureAttackSelector> getBuilder, string expectedTypeName)
    {
        // Arrange
        var health = new CreatureHealth(0);
        var attack = new CreatureAttack(0);

        var modifierApplier = new Mock<IModifierApplier>();
        ICreature? capturedCreature = null;

        modifierApplier
            .Setup(x => x.Apply(It.IsAny<ICreature>()))
            .Callback<ICreature>(creature => capturedCreature = creature);

        // Act
        ICreature creature = getBuilder()
            .WithAttack(attack)
            .WithHealth(health)
            .AddModifier(modifierApplier.Object)
            .Build();

        // Assert
        modifierApplier.Verify(x => x.Apply(It.IsAny<ICreature>()), Times.Once);
        Assert.NotNull(capturedCreature);
        Assert.Equal(expectedTypeName, capturedCreature.GetType().Name);
    }
}