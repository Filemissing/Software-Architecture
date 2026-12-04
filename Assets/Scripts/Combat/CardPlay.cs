public readonly struct CardPlay
{
    public readonly Card card;

    public readonly Combatant target;

    public CardPlay(Card card, Combatant target)
    {
        this.card = card;
        this.target = target;
    }
}
