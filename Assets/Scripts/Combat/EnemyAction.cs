using UnityEngine;

/// <summary>
/// One move an enemy can make. The default deals damage to the player and/or gives the enemy block.
/// For moves with special effects, make a subclass and override Execute, the same way cards override OnPlay.
/// </summary>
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

    /// <summary> Short text for the intent shown above the enemy. Override together with Execute for special moves. </summary>
    public virtual string Describe()
    {
        if (damage > 0 && block > 0) return $"Attack {damage}, Block {block}";
        if (damage > 0) return $"Attack {damage}";
        if (block > 0) return $"Block {block}";
        return name;
    }
}
