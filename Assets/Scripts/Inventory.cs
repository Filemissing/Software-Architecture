using System;
using System.Collections.Generic;
using System.Linq;
using NaughtyAttributes;
using UnityEngine;

public class Inventory : MonoBehaviour
{
    [SerializeField, Dropdown(nameof(CardNames))] List<string> startingDeck = new();

    [NonSerialized] public List<CombatCard> deck = new();

    string[] CardNames => CardLibrary.CombatCardNames.ToArray();

    private void Awake()
    {
        foreach (string cardName in startingDeck)
        {
            CombatCard card = CardLibrary.Create(cardName);
            if (card != null) deck.Add(card);
        }
    }
}
