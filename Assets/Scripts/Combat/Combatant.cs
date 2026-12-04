using UnityEngine;

public abstract class Combatant : MonoBehaviour
{
    [Header("Stats")]
    public int maxHealth;
    public int health;

    [Tooltip("Absorbs damage before health, removed at the start of this combatant's turn (like Slay the Spire)")]
    public int block;

    public virtual void TakeDamage(int damage)
    {
        int blocked = Mathf.Min(block, damage);
        block -= blocked;

        health -= damage - blocked;
        if (health < 0) health = 0;
    }
    public virtual void Heal(int amount)
    {
        health += amount;
        if (health > maxHealth) health = maxHealth;
    }

    public virtual void GainBlock(int amount) => block += amount;

    public virtual void ResetBlock() => block = 0;

    public bool IsDead => health <= 0;

    /// <summary>
    /// Called by CombatManager once it has noticed this combatant is dead (after the card or action that killed it has finished),
    /// so effects that loop over the enemies never have the list change underneath them.
    /// </summary>
    public virtual void Die()
    {

    }
}
