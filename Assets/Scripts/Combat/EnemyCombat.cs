using UnityEngine;

public class EnemyCombat : Combatant
{
    [SerializeField] EnemyData data;

    public EnemyAction NextAction { get; private set; }
    int actionIndex;

    public void Initialize(EnemyData data)
    {
        this.data = data;
        maxHealth = data.maxHealth;
        health = maxHealth;
        actionIndex = 0;

        // use the enemy's sprite and fit the targeting collider around it
        SpriteRenderer spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        if (spriteRenderer != null && data.sprite != null) spriteRenderer.sprite = data.sprite;

        BoxCollider boxCollider = GetComponent<BoxCollider>();
        if (boxCollider != null && spriteRenderer != null && spriteRenderer.sprite != null)
        {
            Bounds bounds = spriteRenderer.sprite.bounds;
            boxCollider.center = bounds.center;
            boxCollider.size = new Vector3(bounds.size.x, bounds.size.y, 0.2f);
        }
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
        ResetBlock();

        if (NextAction != null) NextAction.Execute(this, state);
    }

    public override void Die()
    {
        Destroy(gameObject);
    }
}
