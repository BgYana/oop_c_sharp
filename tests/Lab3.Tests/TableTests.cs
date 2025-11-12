using Itmo.ObjectOrientedProgramming.Lab3.Creatures;
using Itmo.ObjectOrientedProgramming.Lab3.Creatures.Factories;
using Itmo.ObjectOrientedProgramming.Lab3.PlayersTable;
using Itmo.ObjectOrientedProgramming.Lab3.Spells;

using Xunit;
using Xunit.Abstractions;

namespace Itmo.ObjectOrientedProgramming.Lab3.Tests;

public class TableTests
{
    private readonly ITestOutputHelper _output;

    public TableTests(ITestOutputHelper output)
    {
        _output = output;
    }

    [Fact]
    public void AddMoreThanMaximumCreaturesNumber()
    {
        // Arrange
        var table = new Table();

        // Act & Assert
        bool result;
        for (int i = 0; i < Table.MaxCountCreature; i++)
        {
            result = table.TryAddCreature(new AmuletMasterBuilderFactory().GetBuilder().Build());
            Assert.True(result);
        }

        result = table.TryAddCreature(new AmuletMasterBuilderFactory().GetBuilder().Build());
        Assert.False(result);
    }

    [Fact]
    public void AddCreaturesInCorrectOrder()
    {
        // Arrange
        var table = new Table();
        var expectedCreatures = new List<ICreature>()
        {
            new AmuletMasterBuilderFactory().GetBuilder().Build(),
            new BattleAnalystBuilderFactory().GetBuilder().Build(),
            new ImmortalHorrorBuilderFactory().GetBuilder().Build(),
        };

        // Act
        for (int i = 0; i < 3; i++)
        {
            table.TryAddCreature(expectedCreatures[i]);
        }

        // Assert
        var actualCreatures = table.GetCreatures().ToList();

        // Отладочная информация через ITestOutputHelper
        for (int i = 0; i < expectedCreatures.Count; i++)
        {
            ICreature expected = expectedCreatures[i];
            ICreature actual = actualCreatures[i];
            bool areEqual = expected.EqualsTypesAndConfigurations(actual);

            _output.WriteLine($"Index {i}: Equal = {areEqual}");
            _output.WriteLine($"  Expected: {expected.GetType().Name} - HP: {expected.Health}, ATK: {expected.Attack}");
            _output.WriteLine($"  Actual:   {actual.GetType().Name} - HP: {actual.Health}, ATK: {actual.Attack}");
        }

        for (int i = 0; i < expectedCreatures.Count; i++)
        {
            Assert.True(expectedCreatures[i].EqualsTypesAndConfigurations(actualCreatures[i]));
        }
    }

    public static IEnumerable<object[]> CreatureBuilders => new[]
    {
        new object[] { new AmuletProtection() },
        new object[] { new EndurancePotion() },
        new object[] { new MagicMirror() },
        new object[] { new PowerPotion() },
    };

    [Theory]
    [MemberData(nameof(CreatureBuilders))]
    public void ApplySpells(ISpell spell)
    {
        // Arrange
        var table = new Table();
        ICreature viciousWarrior = new ViciousWarriorBuilderFactory().GetBuilder().Build();
        table.TryAddCreature(viciousWarrior);

        // Act
        table.ApplySpell(0, spell);

        // Assert
        Assert.True(table.GetCreatures()[0].EqualsTypesAndConfigurations(spell.Apply(viciousWarrior)));
    }
}