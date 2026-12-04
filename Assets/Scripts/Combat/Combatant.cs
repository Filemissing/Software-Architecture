using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public abstract class Combatant : MonoBehaviour
{
    [Header("Stats")]
    public int maxHealth;
    public int health;

    public int block;

    public List<Power> Powers { get; } = new();

    public virtual void TakeDamage(int damage, Combatant dealer = null)
    {
        int blocked = Mathf.Min(block, damage);
        block -= blocked;

        int hpLost = damage - blocked;
        foreach (Power power in Powers.ToList()) hpLost = power.ModifyHpLost(dealer, this, hpLost);
        hpLost = Mathf.Clamp(hpLost, 0, health);

        health -= hpLost;

        EventBus<DamageReceived>.Publish(new DamageReceived(dealer, this, damage, blocked, hpLost));
    }
    public virtual void Heal(int amount)
    {
        health += amount;
        if (health > maxHealth) health = maxHealth;
    }

    public virtual void GainBlock(int amount)
    {
        if (amount <= 0) return;

        block += amount;
        EventBus<BlockGained>.Publish(new BlockGained(this, amount));
    }

    public virtual void ResetBlock() => block = 0;

    public bool IsDead => health <= 0;

    public virtual void Die()
    {

    }

    public void DealDamage(Combatant target, int baseDamage) => target.TakeDamage(CalculateDamage(target, baseDamage), this);

    public int CalculateDamage(Combatant target, int baseDamage)
    {
        List<Power> involvedPowers = target != null ? Powers.Concat(target.Powers).ToList() : Powers;

        float damage = baseDamage;
        foreach (Power power in involvedPowers) damage += power.ModifyDamageAdditive(this, target);
        foreach (Power power in involvedPowers) damage *= power.ModifyDamageMultiplicative(this, target);

        return Mathf.Max(0, Mathf.FloorToInt(damage));
    }

    public int CalculateBlock(int baseBlock)
    {
        float amount = baseBlock;
        foreach (Power power in Powers) amount += power.ModifyBlockAdditive(this);
        foreach (Power power in Powers) amount *= power.ModifyBlockMultiplicative(this);

        return Mathf.Max(0, Mathf.FloorToInt(amount));
    }

    public void ApplyPower<T>(int amount) where T : Power, new() => ApplyPower(new T(), amount);

    public void ApplyPower(Power power, int amount)
    {
        foreach (Power existingPower in Powers.ToList())
            if (!existingPower.ShouldReceivePower(power)) return;

        Power existing = Powers.Find(p => p.GetType() == power.GetType());
        if (existing != null)
        {
            if (existing.StackType != PowerStackType.Counter) return;

            existing.AddAmount(amount);
            EventBus<PowerApplied>.Publish(new PowerApplied(this, existing, amount));
            return;
        }

        power.Initialize(this, amount);
        Powers.Add(power);
        power.OnApplied();

        EventBus<PowerApplied>.Publish(new PowerApplied(this, power, amount));
    }

    public void RemovePower(Power power)
    {
        if (Powers.Remove(power)) power.OnRemoved();
    }

    public void ClearPowers()
    {
        foreach (Power power in Powers.ToList()) RemovePower(power);
    }

    public T GetPower<T>() where T : Power => Powers.OfType<T>().FirstOrDefault();

    public bool HasPower<T>() where T : Power => GetPower<T>() != null;

    public void StartTurn(CombatState state)
    {
        ResetBlock();
        foreach (Power power in Powers.ToList()) power.AtStartOfTurn(state);

        EventBus<TurnStarted>.Publish(new TurnStarted(this));
    }

    public void EndTurn(CombatState state)
    {
        foreach (Power power in Powers.ToList()) power.AtEndOfTurn(state);

        EventBus<TurnEnded>.Publish(new TurnEnded(this));
    }
}
