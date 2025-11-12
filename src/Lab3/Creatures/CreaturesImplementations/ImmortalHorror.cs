using Itmo.ObjectOrientedProgramming.Lab3.Creatures.Configurations;

namespace Itmo.ObjectOrientedProgramming.Lab3.Creatures.CreaturesImplementations;

public class ImmortalHorror : CreatureBase
{
    private readonly CreatureAttack _initialAttack;
    private bool _resurrected;

    private ImmortalHorror(CreatureHealth health, CreatureAttack attack) : base(health, attack)
    {
        _resurrected = false;
        _initialAttack = attack;
    }

    private ImmortalHorror(ImmortalHorror other) : base(other)
    {
        _resurrected = other._resurrected;
        _initialAttack = other._initialAttack;
    }

    public static ICreatureConfigurationSelector GetBuilder() => new ImmortalHorrorBuilder();

    public override ICreature Clone()
    {
        return new ImmortalHorror(this);
    }

    public override ICreature CLoneWithConfigurations(CreatureHealth health, CreatureAttack attack)
    {
        return new ImmortalHorror(health, attack);
    }

    public override void GetDamage(ICreature? other)
    {
        base.GetDamage(other);
        if (_resurrected || IsAlive()) return;
        _resurrected = true;
        Health = new CreatureHealth(1);
        Attack = _initialAttack;
    }

    private class ImmortalHorrorBuilder : CreatureBuilderBase
    {
        public override ICreature Build()
        {
            ICreature immortalHorror = new ImmortalHorror(
                Health ?? throw new InvalidOperationException(),
                Attack ?? throw new InvalidOperationException());

            return ModifiersAppliers.Aggregate(immortalHorror, (current, modifierApplier) => modifierApplier.Apply(current));
        }
    }
}