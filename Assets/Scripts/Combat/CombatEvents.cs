public struct DamageReceived
{
    public DamageReceived(Combatant dealer, Combatant target, int damage, int blocked, int hpLost)
    {
        this.dealer = dealer;
        this.target = target;
        this.damage = damage;
        this.blocked = blocked;
        this.hpLost = hpLost;
    }
    public Combatant dealer;
    public Combatant target;
    public int damage;
    public int blocked;
    public int hpLost;
}

public struct BlockGained
{
    public BlockGained(Combatant combatant, int amount)
    {
        this.combatant = combatant;
        this.amount = amount;
    }
    public Combatant combatant;
    public int amount;
}

public struct PowerApplied
{
    public PowerApplied(Combatant target, Power power, int amount)
    {
        this.target = target;
        this.power = power;
        this.amount = amount;
    }
    public Combatant target;
    public Power power;
    public int amount;
}

public struct CardPlayed
{
    public CardPlayed(CardPlay play) => this.play = play;
    public CardPlay play;
}

public struct CardDrawn
{
    public CardDrawn(CombatCard card) => this.card = card;
    public CombatCard card;
}

public struct CardExhausted
{
    public CardExhausted(CombatCard card) => this.card = card;
    public CombatCard card;
}

public struct CombatantDied
{
    public CombatantDied(Combatant combatant) => this.combatant = combatant;
    public Combatant combatant;
}

public struct TurnStarted
{
    public TurnStarted(Combatant combatant) => this.combatant = combatant;
    public Combatant combatant;
}

public struct TurnEnded
{
    public TurnEnded(Combatant combatant) => this.combatant = combatant;
    public Combatant combatant;
}

public struct CombatStarted
{
    public CombatStarted(CombatState state) => this.state = state;
    public CombatState state;
}

public struct CombatEnded
{
    public CombatEnded(CombatState state, CombatPhase result)
    {
        this.state = state;
        this.result = result;
    }
    public CombatState state;
    public CombatPhase result;
}
