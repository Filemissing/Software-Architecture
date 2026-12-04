using System;
using UnityEngine;

public class ClassNameAttribute : PropertyAttribute
{
    public readonly Type baseType;

    public ClassNameAttribute(Type baseType) => this.baseType = baseType;
}
