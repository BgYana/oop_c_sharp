using Itmo.ObjectOrientedProgramming.Lab3.Creatures;
using Itmo.ObjectOrientedProgramming.Lab3.Spells;

namespace Itmo.ObjectOrientedProgramming.Lab3.PlayersTable;

public class Table
{
    public static int MaxCountCreature => 7;

    private readonly List<ICreature> _creatures = [];
    private readonly System.Security.Cryptography.RandomNumberGenerator _rng =
        System.Security.Cryptography.RandomNumberGenerator.Create();

    public bool TryAddCreature(ICreature creature)
    {
        if (_creatures.Count >= MaxCountCreature)
        {
            return false;
        }

        AddCreature(creature);
        return true;
    }

    public ICreature? GetRandomAttacker()
    {
        var possibleAttackers = _creatures.Where(c => c.CanAttack()).ToList();

        if (possibleAttackers.Count == 0)
            return null;

        byte[] randomNumber = new byte[4];
        _rng.GetBytes(randomNumber);
        int randomIndex = Math.Abs(BitConverter.ToInt32(randomNumber, 0)) % possibleAttackers.Count;

        return possibleAttackers[randomIndex];
    }

    public ICreature? GetRandomAttackTarget()
    {
        var possibleTargets = _creatures.Where(c => c.IsAlive()).ToList();

        if (possibleTargets.Count == 0)
            return null;

        byte[] randomNumber = new byte[4];
        _rng.GetBytes(randomNumber);
        int randomIndex = Math.Abs(BitConverter.ToInt32(randomNumber, 0)) % possibleTargets.Count;

        return possibleTargets[randomIndex];
    }

    public void ApplySpell(int creatureIndex, ISpell spell)
    {
        _creatures[creatureIndex] = spell.Apply(_creatures[creatureIndex]);
    }

    public Table Clone()
    {
        var clone = new Table();
        foreach (ICreature creature in _creatures)
        {
            clone.AddCreature(creature.Clone());
        }

        return clone;
    }

    public IList<ICreature> GetCreatures()
    {
        return _creatures.Select(creature => creature.Clone()).ToList();
    }

    private void AddCreature(ICreature creature)
    {
        ArgumentNullException.ThrowIfNull(creature);

        if (_creatures.Count >= MaxCountCreature)
            throw new InvalidOperationException($"Cannot add more than {MaxCountCreature} cards to table");

        _creatures.Add(creature.Clone());
    }
}