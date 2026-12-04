using UnityEngine;
using UnityEngine.EventSystems;

public abstract class Card
{
    public abstract string Title { get; }

    public virtual string GetDescription(CardPreviewContext context) => "";

    // art sprite at Assets/Resources/CardArt/<ClassName>.png
    public virtual string ArtPath => $"CardArt/{GetType().Name}";

    // returns false if it can't be played, state is null outside of combat
    public abstract bool Play(CombatState state, CardPlay play);

    public virtual bool RequiresTarget => false;

    public virtual void OnStartDrag(PointerEventData eventData, CardPresenter presenter) { }
    public virtual void OnDrag(PointerEventData eventData, CardPresenter presenter, bool isInPlayArea) { }
    public virtual void OnEndDrag(PointerEventData eventData, CardPresenter presenter) { }
    public virtual void OnPointerEnter(PointerEventData eventData, CardPresenter presenter) { }
    public virtual void OnPointerExit(PointerEventData eventData, CardPresenter presenter) { }
}
