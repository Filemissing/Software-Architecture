using System;
using System.Collections.Generic;
using System.Linq;

public static class ClassLibrary<T> where T : class
{
    static Dictionary<string, Type> types;

    static Dictionary<string, Type> Types => types ??= typeof(T).Assembly.GetTypes()
        .Where(type => type.IsSubclassOf(typeof(T)) && !type.IsAbstract && type.GetConstructor(Type.EmptyTypes) != null)
        .ToDictionary(type => type.Name);

    public static T Create(string name)
    {
        if (name != null && Types.TryGetValue(name, out Type type))
            return (T)Activator.CreateInstance(type);

        UnityEngine.Debug.LogWarning($"[ClassLibrary] No {typeof(T).Name} class named '{name}'.");
        return null;
    }
}
