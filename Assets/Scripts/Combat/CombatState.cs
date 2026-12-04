using System;
using System.Collections.Generic;

public enum CombatPhase { PlayerTurn, EnemyTurn, Won, Lost }

/// <summary>
/// Everything about the current combat. There is one instance, owned by CombatManager, and cards get it in Play
/// so their effects can read and change anything: combatants, piles, energy.
/// It's a class on purpose: cards change this one shared instance directly, so nothing has to be copied back.
/// </summary>
public class CombatState
{
    public const int MAX_HAND_SIZE = 10;

    // combatants
    public PlayerCombat player;
    public List<EnemyCombat> enemies = new();

    // piles, these hold per-combat copies of the deck's cards
    public List<CombatCard> drawPile = new();
    public List<CombatCard> hand = new();
    public List<CombatCard> discardPile = new();
    public List<CombatCard> exhaustPile = new();

    // resources
    public int energy;

    // turn
    public int turn;
    public CombatPhase phase;

    /// <summary> Raised whenever a card enters the hand, so the hand can be shown (CombatManager spawns a CardPresenter). </summary>
    public event Action<CombatCard> onCardAddedToHand;

    /// <summary> Draws cards from the draw pile, shuffling the discard pile in when it runs out (like Slay the Spire). </summary>
    public void DrawCards(int amount)
    {
        for (int i = 0; i < amount; i++)
        {
            if (drawPile.Count == 0)
            {
                if (discardPile.Count == 0) return; // nothing left to draw

                drawPile.AddRange(discardPile);
                discardPile.Clear();
                Shuffle(drawPile);
            }

            CombatCard card = drawPile[^1];
            drawPile.RemoveAt(drawPile.Count - 1);
            AddToHand(card);
        }
    }

    /// <summary> Puts a card in the hand, or in the discard pile if the hand is full. </summary>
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
