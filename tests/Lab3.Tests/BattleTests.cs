using Itmo.ObjectOrientedProgramming.Lab3.BattleMechanics;
using Itmo.ObjectOrientedProgramming.Lab3.Creatures;
using Itmo.ObjectOrientedProgramming.Lab3.Creatures.Configurations;
using Itmo.ObjectOrientedProgramming.Lab3.Creatures.Factories;
using Itmo.ObjectOrientedProgramming.Lab3.PlayersTable;
using Itmo.ObjectOrientedProgramming.Lab3.Spells;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab3.Tests;

public class BattleTests
{
    [Fact]
    public void FirstPlayerWinsOnFirstMove()
    {
        // Arrange
        var table1 = new Table();
        var table2 = new Table();

        table1.TryAddCreature(new MimicChestBuilderFactory().GetBuilder().Build());
        table2.TryAddCreature(new ViciousWarriorBuilderFactory().GetBuilder().Build());

        table2.ApplySpell(0, new PowerPotion());

        var battle = new Battle(table1, table2);

        // Act
        BattleResult result = battle.HaveBattle();

        // Assert
        Assert.Equal(BattleResult.FirstPlayerVictory, result);
    }

    [Fact]
    public void NoAttackersDraw()
    {
        // Arrange
        ICreature passiveCreature = new AmuletMasterBuilderFactory().GetBuilder().WithConfiguration(new CreatureHealth(0), new CreatureAttack(0)).Build();

        var table1 = new Table();
        table1.TryAddCreature(passiveCreature);

        var table2 = new Table();
        table2.TryAddCreature(passiveCreature);

        var battle = new Battle(table1, table2);

        // Act
        BattleResult result = battle.HaveBattle();

        // Assert
        Assert.Equal(BattleResult.Draw, result);
    }

    [Fact]
    public void EndlessBattleEndsInDraw()
    {
        // Arrange
        ICreature mimicChest = new MimicChestBuilderFactory().GetBuilder().WithConfiguration(
            new CreatureHealth(2),
            new CreatureAttack(1)).Build();

        var table1 = new Table();
        table1.TryAddCreature(mimicChest);

        var table2 = new Table();
        table2.TryAddCreature(mimicChest);

        var battle = new Battle(table1, table2);

        // Act
        BattleResult result = battle.HaveBattle();

        // Assert
        Assert.Equal(BattleResult.Draw, result);
    }

    [Fact]
    public void VictoryOfSecondPlayerWithStrongerCreatures()
    {
        // Arrange
        var table1 = new Table();
        table1.TryAddCreature(new BattleAnalystBuilderFactory().GetBuilder().Build());

        var table2 = new Table();
        table2.TryAddCreature(new ImmortalHorrorBuilderFactory().GetBuilder().Build());

        var battle = new Battle(table1, table2);

        // Act
        BattleResult result = battle.HaveBattle();

        // Assert
        Assert.Equal(BattleResult.SecondPlayerVictory, result);
    }

    [Fact]
    public void DrawBothTablesEmpty()
    {
        // Arrange
        var table1 = new Table();
        var table2 = new Table();

        var battle = new Battle(table1, table2);

        // Act
        BattleResult result = battle.HaveBattle();

        // Assert
        Assert.Equal(BattleResult.Draw, result);
    }

    [Fact]
    public void TurnOrderRespected()
    {
        // Arrange
        var table1 = new Table();
        ICreature mimicChest = new MimicChestBuilderFactory().GetBuilder().Build();

        table1.TryAddCreature(mimicChest);
        table1.TryAddCreature(mimicChest);

        var table2 = new Table();
        table2.TryAddCreature(mimicChest);
        table2.TryAddCreature(mimicChest);

        var battle = new Battle(table1, table2);

        // Act
        BattleResult result = battle.HaveBattle();

        // Assert
        Assert.Equal(BattleResult.FirstPlayerVictory, result);
    }

    [Fact]
    public void RandomCombatsShouldProduceVictoriesForBothPlayers()
    {
        // Arrange
        var factories = new List<Func<ICreature>>
        {
            () => new BattleAnalystBuilderFactory().GetBuilder().Build(),
            () => new ViciousWarriorBuilderFactory().GetBuilder().Build(),
            () => new ImmortalHorrorBuilderFactory().GetBuilder().Build(),
            () => new MimicChestBuilderFactory().GetBuilder().Build(),
            () => new AmuletMasterBuilderFactory().GetBuilder().Build(),
        };

        // Act
        using var rng = System.Security.Cryptography.RandomNumberGenerator.Create();
        bool firstPlayerWon = false;
        bool secondPlayerWon = false;

        for (int battleCount = 0; battleCount < 50; battleCount++)
        {
            var table1 = new Table();
            var table2 = new Table();

            const int creatureCount = 7;
            for (int i = 0; i < creatureCount; i++)
            {
                table1.TryAddCreature(factories[GetCryptographicallySecureRandomIndex(rng, factories.Count)]());
                table2.TryAddCreature(factories[GetCryptographicallySecureRandomIndex(rng, factories.Count)]());
            }

            var battle = new Battle(table1, table2);
            BattleResult result = battle.HaveBattle();

            if (result == BattleResult.FirstPlayerVictory)
                firstPlayerWon = true;
            else if (result == BattleResult.SecondPlayerVictory)
                secondPlayerWon = true;

            Assert.IsType<BattleResult>(result);
        }

        // Assert
        Assert.True(firstPlayerWon);
        Assert.True(secondPlayerWon);
    }

    private static int GetCryptographicallySecureRandomIndex(System.Security.Cryptography.RandomNumberGenerator rng, int maxValue)
    {
        byte[] randomNumber = new byte[4];
        rng.GetBytes(randomNumber);
        int randomInt = Math.Abs(BitConverter.ToInt32(randomNumber, 0));
        return randomInt % maxValue;
    }
}