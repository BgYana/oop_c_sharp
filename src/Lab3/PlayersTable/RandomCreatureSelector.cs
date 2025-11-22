using Itmo.ObjectOrientedProgramming.Lab3.Creatures;

namespace Itmo.ObjectOrientedProgramming.Lab3.PlayersTable;

public class RandomCreatureSelector : ICreatureSelector
{
    private readonly System.Security.Cryptography.RandomNumberGenerator _randomNumberGenerator =
        System.Security.Cryptography.RandomNumberGenerator.Create();

    public ICreature? SelectCreature(IEnumerable<ICreature> creatures)
    {
        var creatureList = creatures.ToList();

        if (creatureList.Count == 0)
            return null;

        byte[] randomNumber = new byte[4];
        _randomNumberGenerator.GetBytes(randomNumber);
        int randomIndex = Math.Abs(BitConverter.ToInt32(randomNumber, 0)) % creatureList.Count;

        return creatureList[randomIndex];
    }
}