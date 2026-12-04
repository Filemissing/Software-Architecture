using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class CardPresenter : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerEnterHandler, IPointerExitHandler
{
    static float ACTIVATION_HEIGHT_PERCENTAGE = .3f;

    [System.NonSerialized] public Card card;

    [Header("References")]
    public Image background;
    public Image descriptionBackground;
    public Image titleBackground;

    public Image art;

    public TMP_Text title;
    public TMP_Text description;
    public TMP_Text cost;

    private void Start()
    {
        UpdateVisuals();
    }

    void UpdateVisuals()
    {
        Sprite cardArt = Resources.Load<Sprite>(card.ArtPath);
        if (cardArt != null) art.sprite = cardArt;

        title.text = card.Title;
        description.text = card.Description;

        if (cost != null)
        {
            cost.gameObject.SetActive(card is CombatCard);
            if (card is CombatCard combatCard) cost.text = combatCard.Cost.ToString();
        }
    }

    // dragging logic
    bool isDragging = false;
    Transform oldParent;
    // the input module sends drag events per mouse button, only left may drag
    bool IsDragButton(PointerEventData eventData) => eventData.button == PointerEventData.InputButton.Left;

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (!IsDragButton(eventData) || isDragging) return;

        isDragging = true;
        oldParent = transform.parent;
        transform.SetParent(transform.root, true);

        Cardbar.instance.RemoveCard(this);

        // reset display
        RectTransform rectTransform = transform as RectTransform;
        rectTransform.pivot = new Vector2(0.5f, 0.5f);
        rectTransform.DORotate(Vector2.zero, .2f).SetEase(Ease.OutSine);

        card.OnStartDrag(eventData, this);
    }
    public void OnDrag(PointerEventData eventData)
    {
        if (!IsDragButton(eventData) || !isDragging) return;
        
        card.OnDrag(eventData, this, eventData.position.y / Screen.height >= ACTIVATION_HEIGHT_PERCENTAGE);

        transform.position = eventData.position;
    }
    public void OnEndDrag(PointerEventData eventData)
    {
        if (!IsDragButton(eventData) || !isDragging) return;

        isDragging = false;

        card.OnEndDrag(eventData, this);

        if (eventData.position.y >= Screen.height * ACTIVATION_HEIGHT_PERCENTAGE)
        {
            CombatManager combat = CombatManager.instance;
            CombatState state = combat != null ? combat.State : null;
            CardPlay play = new CardPlay(card, combat != null ? combat.FindTarget(eventData.position) : null);

            if (card.Play(state, play))
            {
                if (combat != null) combat.AfterCardPlayed(play);

                Destroy(gameObject);
                return;
            }
        }

        transform.SetParent(oldParent, true);
        Cardbar.instance.AddCard(this);
    }

    private void OnDestroy()
    {
        transform.DOKill();
    }
    public void OnPointerEnter(PointerEventData eventData)
    {
        card.OnPointerEnter(eventData, this);
    }
    public void OnPointerExit(PointerEventData eventData)
    {
        card.OnPointerExit(eventData, this);
    }

    // factory method
    public static CardPresenter Create(Card card)
    {
        CardPresenter presenter = Instantiate(Cards.instance.baseCardPrefab);
        presenter.card = card;
        return presenter;
    }
}
