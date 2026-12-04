using UnityEngine;
using UnityEngine.EventSystems;

public enum CardType { Attack, Skill, Power }
public enum CardRarity { Basic, Common, Uncommon, Rare }

public enum TargetType
{
    /// <summary> No target, play.target is null. </summary>
    None,
    /// <summary> play.target is the player. </summary>
    Self,
    /// <summary> Has to be dropped on an enemy, play.target is that enemy. </summary>
    Enemy,
    /// <summary> Affects every enemy, play.target is null: use state.enemies. </summary>
    AllEnemies,
}

/// <summary>
/// Base class for combat cards. Every card is its own class that declares its stats in the constructor:
///
///     public class Strike : CombatCard
///     {
///         public Strike() : base(1, CardType.Attack, CardRarity.Basic, TargetType.Enemy) { }
///         protected override void OnPlay(CombatState state, CardPlay play) { play.target.TakeDamage(6); }
///     }
///
/// Energy cost, target resolving and moving the card between piles are all handled here, so OnPlay only contains the effect.
/// Cards are plain classes: the deck holds instances, combat works on clones of them (see Clone).
/// </summary>
public abstract class CombatCard : Card
{
    // set in the constructor and deliberately not serialized, so the class is the only source of truth
    public int Cost { get; protected set; }
    public CardType Type { get; }
    public CardRarity Rarity { get; }
    public TargetType Target { get; }

    /// <summary> Override to true to move the card to the exhaust pile instead of the discard pile after playing it. </summary>
    public virtual bool Exhausts => false;

    public override bool RequiresTarget => Target == TargetType.Enemy;

    protected CombatCard(int cost, CardType type, CardRarity rarity, TargetType target)
    {
        Cost = cost;
        Type = type;
        Rarity = rarity;
        Target = target;
    }

    /// <summary>
    /// A copy with the same values, used to give every combat its own cards (like CreateClone in Slay the Spire 2),
    /// so changes during combat (cost, temporary upgrades) don't stick to the deck.
    /// Shallow: override it if a card holds lists or other objects that each copy needs its own version of.
    /// </summary>
    public virtual CombatCard Clone() => (CombatCard)MemberwiseClone();

    /// <summary> The card's effect. Cost has been paid and play.target is resolved according to Target. </summary>
    protected abstract void OnPlay(CombatState state, CardPlay play);

    /// <summary> Extra conditions for playing the card, on top of energy and target. Override for cards like Clash. </summary>
    public virtual bool CanPlay(CombatState state, CardPlay play) => true;

    public sealed override bool Play(CombatState state, CardPlay play)
    {
        if (!IsPlayable(state, play)) return false;

        play = ResolveTarget(state, play);

        state.energy -= Cost;
        state.hand.Remove(this);

        OnPlay(state, play);

        if (Exhausts) state.exhaustPile.Add(this);
        else state.discardPile.Add(this);

        return true;
    }

    /// <summary> Checks everything needed to play the card: being in combat and in the hand, energy, target, and CanPlay. </summary>
    public bool IsPlayable(CombatState state, CardPlay play)
    {
        if (state == null) return false; // not in combat
        if (state.phase != CombatPhase.PlayerTurn) return false;
        if (!state.hand.Contains(this)) return false;
        if (state.energy < Cost) return false;
        if (Target == TargetType.Enemy && !(play.target is EnemyCombat enemy && !enemy.IsDead)) return false;

        return CanPlay(state, play);
    }

    CardPlay ResolveTarget(CombatState state, CardPlay play)
    {
        switch (Target)
        {
            case TargetType.Self: return new CardPlay(play.card, state.player);
            case TargetType.Enemy: return play; // already checked to be an enemy
            default: return new CardPlay(play.card, null);
        }
    }

    public override void OnDrag(PointerEventData eventData, CardPresenter presenter, bool isInPlayArea)
    {
        // highlight when letting go would play the card
        CombatManager combat = CombatManager.instance;
        bool playable = combat != null && IsPlayable(combat.State, new CardPlay(this, combat.FindTarget(eventData.position)));

        presenter.background.color = isInPlayArea && playable ? Color.yellow : Color.white;
    }
}
