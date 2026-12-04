public readonly struct CardPreviewContext
{
    public readonly CombatState state;
    public readonly Combatant target;

    public CardPreviewContext(CombatState state, Combatant target)
    {
        this.state = state;
        this.target = target;
    }

    public static CardPreviewContext None => new CardPreviewContext(null, null);
}
