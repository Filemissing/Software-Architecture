using UnityEngine;

public class PlayerCombat : Combatant
{
    [Header("Turn")]
    [Tooltip("Energy at the start of every turn")]
    public int energyPerTurn = 3;
    [Tooltip("Cards drawn at the start of every turn")]
    public int cardsPerTurn = 5;
}
