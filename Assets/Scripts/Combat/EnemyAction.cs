using UnityEngine;

[CreateAssetMenu(fileName = "EnemyAction", menuName = "Scriptable Objects/EnemyAction")]
public class EnemyAction : ScriptableObject
{
    public int damage;
    public int block;

    public virtual void Execute(EnemyCombat user, CombatState state)
    {
        if (damage > 0) state.player.TakeDamage(damage);
        if (block > 0) user.GainBlock(block);
    }

    public virtual string Describe()
    {
        if (damage > 0 && block > 0) return $"Attack {damage}, Block {block}";
        if (damage > 0) return $"Attack {damage}";
        if (block > 0) return $"Block {block}";
        return name;
    }
}
