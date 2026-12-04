using System;
using System.Collections.Generic;
using System.Linq;

/// <summary>
/// Finds every combat card class automatically (like Slay the Spire 2 registers its CardModels), so adding a card
/// is just writing the class. Cards can then be stored and created by name, e.g. in the starting deck.
/// </summary>
public static class CardLibrary
{
    static Dictionary<string, Type> combatCards;

    static Dictionary<string, Type> CombatCards => combatCards ??= typeof(CombatCard).Assembly.GetTypes()
        .Where(type => type.IsSubclassOf(typeof(CombatCard)) && !type.IsAbstract && type.GetConstructor(Type.EmptyTypes) != null)
        .ToDictionary(type => type.Name);

    /// <summary> Class names of all combat cards that can be created by name (non-abstract, with a parameterless constructor). </summary>
    public static IEnumerable<string> CombatCardNames => CombatCards.Keys.OrderBy(name => name);

    /// <summary> Creates a new instance of the card with the given class name, or null if there is none. </summary>
    public static CombatCard Create(string name)
    {
        if (name != null && CombatCards.TryGetValue(name, out Type type))
            return (CombatCard)Activator.CreateInstance(type);

        UnityEngine.Debug.LogWarning($"[CardLibrary] No combat card class named '{name}'.");
        return null;
    }
}
