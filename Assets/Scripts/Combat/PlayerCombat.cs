using System.Linq;
using UnityEngine;

public class PlayerCombat : Combatant
{
    [Header("Turn")]
    public int energyPerTurn = 3;
    public int cardsPerTurn = 5;

    public int CalculateEnergyPerTurn() => Mathf.Max(0, energyPerTurn + Powers.Sum(power => power.ModifyEnergyPerTurn()));

    public int CalculateCardsDrawnPerTurn() => Mathf.Max(0, cardsPerTurn + Powers.Sum(power => power.ModifyCardsDrawnPerTurn()));
}
