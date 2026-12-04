using UnityEngine;

public class EnemyCombat : Combatant
{
    [SerializeField] EnemyData data;

    /// <summary> The action this enemy will take on its next turn, chosen at the start of the player's turn so it can be shown as an intent. </summary>
    public EnemyAction NextAction { get; private set; }
    int actionIndex;

    public void Initialize(EnemyData data)
    {
        this.data = data;
        maxHealth = data.maxHealth;
        health = maxHealth;
        actionIndex = 0;

        // visuals: use the enemy's sprite and fit the collider (used for targeting) around it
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

    /// <summary> Picks the next action. For now enemies cycle through their actions in order, so patterns can be designed in the asset. </summary>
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
        ResetBlock(); // like Slay the Spire, block lasts until the start of the owner's next turn

        if (NextAction != null) NextAction.Execute(this, state);
    }

    public override void Die()
    {
        Destroy(gameObject);
    }
}
