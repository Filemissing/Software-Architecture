using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "EnemyAction", menuName = "Scriptable Objects/EnemyAction")]
public class EnemyAction : ScriptableObject
{
    public int damage;
    public int block;
    public List<PowerApplication> powers = new();

    public void Execute(EnemyCombat user, CombatState state)
    {
        if (damage > 0) user.DealDamage(state.player, damage);
        if (block > 0) user.GainBlock(user.CalculateBlock(block));

        foreach (PowerApplication application in powers)
            application.Apply(user, state);
    }

    public string Describe(EnemyCombat user, CombatState state)
    {
        List<string> parts = new();

        if (damage > 0) parts.Add($"Attack {user.CalculateDamage(state.player, damage)}");
        if (block > 0) parts.Add($"Block {user.CalculateBlock(block)}");
        if (powers.Exists(application => application.target == PowerTarget.Self)) parts.Add("Buff");
        if (powers.Exists(application => application.target == PowerTarget.Player)) parts.Add("Debuff");

        return parts.Count > 0 ? string.Join(", ", parts) : name;
    }
}
