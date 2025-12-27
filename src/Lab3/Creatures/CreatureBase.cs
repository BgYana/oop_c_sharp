using Itmo.ObjectOrientedProgramming.Lab3.Creatures.Configurations;

namespace Itmo.ObjectOrientedProgramming.Lab3.Creatures;

public abstract class CreatureBase : ICreature
{
    public CreatureHealth Health { get; protected set; }

    public CreatureAttack Attack { get; protected set; }

    protected CreatureBase(CreatureHealth health, CreatureAttack attack)
    {
        Health = health;
        Attack = attack;
    }

    protected CreatureBase(CreatureBase other)
    {
        Health = other.Health;
        Attack = other.Attack;
    }

    public bool IsAlive()
    {
        return Health.Value > 0;
    }

    public bool CanAttack()
    {
        return IsAlive() && (Attack.Value > 0);
    }

    public virtual void CauseDamage(ICreature target)
    {
        target.GetDamage(this);
    }

    public virtual void GetDamage(ICreature attacker)
    {
        Health = new CreatureHealth(Health.Value - attacker.Attack.Value);
    }

    public abstract ICreature Clone();

    public ICreature ChangeHealth(CreatureHealth newHealth)
    {
        Health = newHealth;
        return this;
    }

    public ICreature ChangeAttack(CreatureAttack newAttack)
    {
        Attack = newAttack;
        return this;
    }

    public bool EqualsTypesAndConfigurations(ICreature? other)
    {
        return other is not null && GetType() == other.GetType() &&
                                     Health.Equals(other.Health) &&
                                     Attack.Equals(other.Attack);
    }
}