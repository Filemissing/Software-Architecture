using System;
using System.Collections.Generic;
using UnityEngine;

public class Inventory : MonoBehaviour
{
    [SerializeField, ClassName(typeof(CombatCard))] List<string> startingDeck = new();

    [NonSerialized] public List<CombatCard> deck = new();

    private void Awake()
    {
        foreach (string cardName in startingDeck)
        {
            CombatCard card = ClassLibrary<CombatCard>.Create(cardName);
            if (card != null) deck.Add(card);
        }
    }
}
