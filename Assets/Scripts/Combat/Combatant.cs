using UnityEngine;

public abstract class Combatant : MonoBehaviour
{
    [Header("Stats")]
    public int maxHealth;
    public int health;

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

    public virtual void Die()
    {

    }
}
