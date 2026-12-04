public enum PowerType { Buff, Debuff }
public enum PowerStackType { Counter, Single }

public abstract class Power
{
    public Combatant Owner { get; private set; }
    public int Amount { get; private set; }

    public abstract string Title { get; }
    public abstract PowerType Type { get; }
    public abstract PowerStackType StackType { get; }
    public virtual string Description => "";

    public void Initialize(Combatant owner, int amount)
    {
        Owner = owner;
        Amount = amount;
    }

    public void AddAmount(int amount)
    {
        Amount += amount;
        if (StackType == PowerStackType.Counter && Amount <= 0) Owner.RemovePower(this);
    }

    public virtual void OnApplied() { }
    public virtual void OnRemoved() { }

    public virtual void AtStartOfTurn(CombatState state) { }
    public virtual void AtEndOfTurn(CombatState state) { }

    public virtual int ModifyDamageAdditive(Combatant dealer, Combatant target) => 0;
    public virtual float ModifyDamageMultiplicative(Combatant dealer, Combatant target) => 1;

    public virtual int ModifyBlockAdditive(Combatant target) => 0;
    public virtual float ModifyBlockMultiplicative(Combatant target) => 1;

    public virtual int ModifyHpLost(Combatant dealer, Combatant target, int hpLost) => hpLost;

    public virtual bool ShouldReceivePower(Power power) => true;

    public virtual bool CanPlayCard(CombatCard card) => true;
    public virtual int ModifyCardCost(CombatCard card) => 0;

    public virtual int ModifyCardsDrawnPerTurn() => 0;
    public virtual int ModifyEnergyPerTurn() => 0;
}
