using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// Base class for every card. Cards are plain C# classes (like CardModel in Slay the Spire 2): no asset per card,
/// everything about a card lives in its class. Create one with new, or from a type name through CardLibrary.
/// The frame sprites come from the card prefab, the art is found by naming convention (see ArtPath).
/// </summary>
public abstract class Card
{
    public abstract string Title { get; }

    /// <summary> Built from the card's values, so the text can't get out of sync with what the card does. </summary>
    public virtual string Description => "";

    /// <summary>
    /// Resources path of the card's art: put a sprite at Assets/Resources/CardArt/ClassName.png.
    /// Without one the card prefab's default art is shown. Override to share art between cards.
    /// </summary>
    public virtual string ArtPath => $"CardArt/{GetType().Name}";

    /// <summary>
    /// Resolves the card. Returns false if it can't be played, in which case it goes back to the hand.
    /// state is the current combat, null outside of combat (exploration cards).
    /// </summary>
    public abstract bool Play(CombatState state, CardPlay play);

    /// <summary> True if the card has to be dropped on an enemy, like an attack in Slay the Spire. </summary>
    public virtual bool RequiresTarget => false;

    public virtual void OnStartDrag(PointerEventData eventData, CardPresenter presenter) { }
    public virtual void OnDrag(PointerEventData eventData, CardPresenter presenter, bool isInPlayArea) { }
    public virtual void OnEndDrag(PointerEventData eventData, CardPresenter presenter) { }
    public virtual void OnPointerEnter(PointerEventData eventData, CardPresenter presenter) { }
    public virtual void OnPointerExit(PointerEventData eventData, CardPresenter presenter) { }
}
