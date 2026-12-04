using System;
using System.Collections.Generic;
using System.Linq;

public enum CombatPhase { PlayerTurn, EnemyTurn, Won, Lost }

public class CombatState
{
    public const int MAX_HAND_SIZE = 10;

    // combatants
    public PlayerCombat player;
    public List<EnemyCombat> enemies = new();

    // piles
    public List<CombatCard> drawPile = new();
    public List<CombatCard> hand = new();
    public List<CombatCard> discardPile = new();
    public List<CombatCard> exhaustPile = new();

    // resources
    public int energy;

    // turn
    public int turn;
    public CombatPhase phase;

    public event Action<CombatCard> onCardAddedToHand;

    public IEnumerable<Combatant> Combatants => enemies.Prepend<Combatant>(player);
    public IEnumerable<Power> AllPowers => Combatants.SelectMany(combatant => combatant.Powers);

    public void DrawCards(int amount)
    {
        for (int i = 0; i < amount; i++)
        {
            if (drawPile.Count == 0)
            {
                if (discardPile.Count == 0) return;

                drawPile.AddRange(discardPile);
                discardPile.Clear();
                Shuffle(drawPile);
            }

            CombatCard card = drawPile[^1];
            drawPile.RemoveAt(drawPile.Count - 1);
            AddToHand(card);
            EventBus<CardDrawn>.Publish(new CardDrawn(card));
        }
    }

    public void AddToHand(CombatCard card)
    {
        if (hand.Count >= MAX_HAND_SIZE)
        {
            discardPile.Add(card);
            return;
        }

        hand.Add(card);
        onCardAddedToHand?.Invoke(card);
    }

    public static void Shuffle<T>(List<T> list)
    {
        // Fisher-Yates
        for (int i = list.Count - 1; i > 0; i--)
        {
            int j = UnityEngine.Random.Range(0, i + 1);
            (list[i], list[j]) = (list[j], list[i]);
        }
    }
}
