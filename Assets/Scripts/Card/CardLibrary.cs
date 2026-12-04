using System;
using System.Collections.Generic;
using System.Linq;

public static class CardLibrary
{
    static Dictionary<string, Type> combatCards;

    static Dictionary<string, Type> CombatCards => combatCards ??= typeof(CombatCard).Assembly.GetTypes()
        .Where(type => type.IsSubclassOf(typeof(CombatCard)) && !type.IsAbstract && type.GetConstructor(Type.EmptyTypes) != null)
        .ToDictionary(type => type.Name);

    public static IEnumerable<string> CombatCardNames => CombatCards.Keys.OrderBy(name => name);

    public static CombatCard Create(string name)
    {
        if (name != null && CombatCards.TryGetValue(name, out Type type))
            return (CombatCard)Activator.CreateInstance(type);

        UnityEngine.Debug.LogWarning($"[CardLibrary] No combat card class named '{name}'.");
        return null;
    }
}
