using UnityEngine;

public class EnemyCombat : Combatant
{
    [SerializeField] EnemyData data;

    [Header("Targeting")]
    [SerializeField] float hitboxPadding = 1.15f;
    [SerializeField] float outlineWidth = 0.05f;
    [SerializeField] Color outlineColor = Color.white;

    public EnemyAction NextAction { get; private set; }
    int actionIndex;
    LineRenderer targetOutline;

    public void Initialize(EnemyData data)
    {
        this.data = data;
        maxHealth = data.maxHealth;
        health = maxHealth;
        actionIndex = 0;

        // use the enemy's sprite and fit the targeting collider around it
        SpriteRenderer spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        if (spriteRenderer != null && data.sprite != null) spriteRenderer.sprite = data.sprite;

        if (spriteRenderer != null && spriteRenderer.sprite != null) CreateHitbox(spriteRenderer);
    }

    void CreateHitbox(SpriteRenderer spriteRenderer)
    {
        Bounds spriteBounds = spriteRenderer.sprite.bounds;
        Vector3 min = transform.InverseTransformPoint(spriteRenderer.transform.TransformPoint(spriteBounds.min));
        Vector3 max = transform.InverseTransformPoint(spriteRenderer.transform.TransformPoint(spriteBounds.max));

        Vector3 center = (min + max) / 2;
        float size = Mathf.Max(Mathf.Abs(max.x - min.x), Mathf.Abs(max.y - min.y)) * hitboxPadding;

        BoxCollider boxCollider = GetComponent<BoxCollider>();
        if (boxCollider == null) boxCollider = gameObject.AddComponent<BoxCollider>();
        boxCollider.center = center;
        boxCollider.size = new Vector3(size, size, 0.2f);

        if (targetOutline == null)
        {
            targetOutline = new GameObject("Target Outline").AddComponent<LineRenderer>();
            targetOutline.transform.SetParent(transform, false);
        }

        float half = size / 2;
        targetOutline.useWorldSpace = false;
        targetOutline.loop = true;
        targetOutline.positionCount = 4;
        targetOutline.SetPositions(new[]
        {
            center + new Vector3(-half, -half, 0),
            center + new Vector3(-half, half, 0),
            center + new Vector3(half, half, 0),
            center + new Vector3(half, -half, 0),
        });
        targetOutline.widthMultiplier = outlineWidth;
        targetOutline.startColor = targetOutline.endColor = outlineColor;
        targetOutline.sharedMaterial = spriteRenderer.sharedMaterial;
        targetOutline.sortingLayerID = spriteRenderer.sortingLayerID;
        targetOutline.sortingOrder = spriteRenderer.sortingOrder + 1;
        targetOutline.enabled = false;
    }

    public void SetTargeted(bool targeted)
    {
        if (targetOutline != null) targetOutline.enabled = targeted;
    }

    public void ChooseNextAction()
    {
        if (data.actions == null || data.actions.Length == 0)
        {
            NextAction = null;
            return;
        }

        NextAction = data.actions[actionIndex % data.actions.Length];
        actionIndex++;
    }

    public void TakeTurn(CombatState state)
    {
        StartTurn(state);

        if (NextAction != null) NextAction.Execute(this, state);

        EndTurn(state);
    }

    public string DescribeIntent(CombatState state) => NextAction != null && state != null ? NextAction.Describe(this, state) : "";

    public override void Die()
    {
        Destroy(gameObject);
    }
}
