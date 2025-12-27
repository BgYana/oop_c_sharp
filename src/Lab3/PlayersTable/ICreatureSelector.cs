using Itmo.ObjectOrientedProgramming.Lab3.Creatures;

namespace Itmo.ObjectOrientedProgramming.Lab3.PlayersTable;

public interface ICreatureSelector
{
    ICreature? SelectCreature(IEnumerable<ICreature> creatures);
}