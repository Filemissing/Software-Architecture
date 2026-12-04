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

    [SerializeField, Range(0, 1)] float unplayableAlpha = 0.6f;

    CanvasGroup canvasGroup;
    Combatant previewTarget;

    private void Start()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup == null) canvasGroup = gameObject.AddComponent<CanvasGroup>();

        Sprite cardArt = Resources.Load<Sprite>(card.ArtPath);
        if (cardArt != null) art.sprite = cardArt;

        title.text = card.Title;
        if (cost != null) cost.gameObject.SetActive(card is CombatCard);

        RefreshValues();
    }

    private void Update()
    {
        RefreshValues();
    }

    void RefreshValues()
    {
        CombatState state = CombatManager.instance != null ? CombatManager.instance.State : null;
        CardPreviewContext context = new CardPreviewContext(state, isDragging ? previewTarget : null);

        description.text = card.GetDescription(context);

        if (card is not CombatCard combatCard) return;

        if (cost != null) cost.text = CardText.Colorize(combatCard.GetCost(state), combatCard.Cost, higherIsBetter: false);

        bool dimmed = state != null && !combatCard.IsPlayableIgnoringTarget(state);
        canvasGroup.alpha = dimmed ? unplayableAlpha : 1;
    }

    // dragging logic
    bool isDragging = false;
    bool isTargeting = false;
    Vector2 pointerPosition;
    Tween targetingMove;
    Transform oldParent;
    // the input module sends drag events per mouse button, only left may drag
    bool IsDragButton(PointerEventData eventData) => eventData.button == PointerEventData.InputButton.Left;

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (!IsDragButton(eventData) || isDragging) return;

        isDragging = true;
        oldParent = transform.parent;
        transform.SetParent(transform.root, true);
        transform.SetAsLastSibling();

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
        
        pointerPosition = eventData.position;
        bool isInPlayArea = eventData.position.y / Screen.height >= ACTIVATION_HEIGHT_PERCENTAGE;

        SetTargeting(card.RequiresTarget && isInPlayArea);
        SetPreviewTarget(isTargeting && CombatManager.instance != null ? CombatManager.instance.FindTarget(eventData.position) : null);

        card.OnDrag(eventData, this, isInPlayArea);

        if (!isTargeting) transform.position = eventData.position;
    }

    private void LateUpdate()
    {
        if (isTargeting) TargetingArrow.Show(transform.root).SetPoints(TopCenter(), pointerPosition, previewTarget is EnemyCombat);
    }

    void SetTargeting(bool targeting)
    {
        if (targeting == isTargeting) return;
        isTargeting = targeting;

        targetingMove?.Kill();

        if (targeting) targetingMove = transform.DOMove(Cardbar.instance.TargetingPosition, .1f).SetEase(Ease.OutSine);
        else TargetingArrow.Hide();
    }

    void SetPreviewTarget(Combatant target)
    {
        if (target == previewTarget) return;

        if (previewTarget is EnemyCombat oldEnemy) oldEnemy.SetTargeted(false);
        if (target is EnemyCombat newEnemy) newEnemy.SetTargeted(true);

        previewTarget = target;
    }

    Vector2 TopCenter()
    {
        Vector3[] corners = new Vector3[4];
        ((RectTransform)transform).GetWorldCorners(corners);
        return (corners[1] + corners[2]) / 2;
    }
    public void OnEndDrag(PointerEventData eventData)
    {
        if (!IsDragButton(eventData) || !isDragging) return;

        isDragging = false;
        SetTargeting(false);
        SetPreviewTarget(null);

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
        if (isTargeting) TargetingArrow.Hide();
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
