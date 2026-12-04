/// <summary>
/// Information about one specific play of a card. It's a struct instead of a plain target parameter so it can be
/// handed as a whole to anything that reacts to a card being played later on (like AfterCardPlayed hooks for relics
/// and powers in Slay the Spire), and so new info can be added without changing every Play signature.
/// </summary>
public readonly struct CardPlay
{
    public readonly Card card;

    /// <summary> The combatant the card was dropped on, null if it wasn't dropped on one. </summary>
    public readonly Combatant target;

    public CardPlay(Card card, Combatant target)
    {
        this.card = card;
        this.target = target;
    }
}
