using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;

public enum CardType { Attack, Skill, Power }
public enum CardRarity { Basic, Common, Uncommon, Rare }

public enum TargetType
{
    None,
    Self,
    Enemy,
    AllEnemies,
}

public abstract class CombatCard : Card
{
    public int Cost { get; protected set; }
    public CardType Type { get; }
    public CardRarity Rarity { get; }
    public TargetType Target { get; }

    public virtual bool Exhausts => false;

    public override bool RequiresTarget => Target == TargetType.Enemy;

    protected CombatCard(int cost, CardType type, CardRarity rarity, TargetType target)
    {
        Cost = cost;
        Type = type;
        Rarity = rarity;
        Target = target;
    }

    // shallow copy, override if a card holds objects each copy needs its own version of
    public virtual CombatCard Clone() => (CombatCard)MemberwiseClone();

    protected abstract void OnPlay(CombatState state, CardPlay play);

    public virtual bool CanPlay(CombatState state, CardPlay play) => true;

    public int GetCost(CombatState state) => state == null ? Cost : Mathf.Max(0, Cost + state.AllPowers.Sum(power => power.ModifyCardCost(this)));

    public sealed override bool Play(CombatState state, CardPlay play)
    {
        if (!IsPlayable(state, play)) return false;

        play = ResolveTarget(state, play);

        state.energy -= GetCost(state);
        state.hand.Remove(this);

        OnPlay(state, play);

        if (Type == CardType.Power) return true;

        if (Exhausts)
        {
            state.exhaustPile.Add(this);
            EventBus<CardExhausted>.Publish(new CardExhausted(this));
        }
        else state.discardPile.Add(this);

        return true;
    }

    public bool IsPlayable(CombatState state, CardPlay play)
    {
        if (!IsPlayableIgnoringTarget(state)) return false;
        if (Target == TargetType.Enemy && !(play.target is EnemyCombat enemy && !enemy.IsDead)) return false;

        return CanPlay(state, play);
    }

    public bool IsPlayableIgnoringTarget(CombatState state)
    {
        if (state == null) return false;
        if (state.phase != CombatPhase.PlayerTurn) return false;
        if (!state.hand.Contains(this)) return false;
        if (state.energy < GetCost(state)) return false;

        return state.AllPowers.All(power => power.CanPlayCard(this));
    }

    CardPlay ResolveTarget(CombatState state, CardPlay play)
    {
        switch (Target)
        {
            case TargetType.Self: return new CardPlay(play.card, state.player);
            case TargetType.Enemy: return play;
            default: return new CardPlay(play.card, null);
        }
    }

    public override void OnDrag(PointerEventData eventData, CardPresenter presenter, bool isInPlayArea)
    {
        CombatManager combat = CombatManager.instance;
        bool playable = combat != null && IsPlayable(combat.State, new CardPlay(this, combat.FindTarget(eventData.position)));

        presenter.background.color = isInPlayArea && playable ? Color.yellow : Color.white;
    }
}
