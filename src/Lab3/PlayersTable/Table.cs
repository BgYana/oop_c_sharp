using Itmo.ObjectOrientedProgramming.Lab3.Creatures;
using Itmo.ObjectOrientedProgramming.Lab3.Spells;

namespace Itmo.ObjectOrientedProgramming.Lab3.PlayersTable;

public class Table
{
    public static int MaxCountCreature => 7;

    private readonly List<ICreature> _creatures = [];
    private readonly ICreatureSelector _creatureSelector;

    public Table() : this(new RandomCreatureSelector())
    {
    }

    public Table(ICreatureSelector creatureSelector)
    {
        _creatureSelector = creatureSelector;
    }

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
        IEnumerable<ICreature> possibleAttackers = _creatures.Where(c => c.CanAttack());
        return _creatureSelector.SelectCreature(possibleAttackers);
    }

    public ICreature? GetRandomAttackTarget()
    {
        IEnumerable<ICreature> possibleTargets = _creatures.Where(c => c.IsAlive());
        return _creatureSelector.SelectCreature(possibleTargets);
    }

    public void ApplySpell(int creatureIndex, ISpell spell)
    {
        _creatures[creatureIndex] = spell.Apply(_creatures[creatureIndex]);
    }

    public Table Clone()
    {
        var clone = new Table(_creatureSelector);
        _creatures.Select(creature => creature.Clone()).ToList().ForEach(clone.AddCreature);
        return clone;
    }

    public IList<ICreature> GetCreatures()
    {
        return _creatures.Select(creature => creature.Clone()).ToList();
    }

    private void AddCreature(ICreature? creature)
    {
        ArgumentNullException.ThrowIfNull(creature);

        if (_creatures.Count >= MaxCountCreature)
            throw new InvalidOperationException($"Cannot add more than {MaxCountCreature} cards to table");

        _creatures.Add(creature.Clone());
    }
}