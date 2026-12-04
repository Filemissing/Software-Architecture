using System;
using System.Collections.Generic;
using System.Linq;
using NaughtyAttributes;
using UnityEngine;

public class Inventory : MonoBehaviour
{
    [Tooltip("The cards the player starts with, by card class name")]
    [SerializeField, Dropdown(nameof(CardNames))] List<string> startingDeck = new();

    /// <summary> The player's current deck. Combat works on clones of these, so changes made during combat don't stick. </summary>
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
