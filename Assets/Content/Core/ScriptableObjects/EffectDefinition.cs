using System;
using UnityEngine;

public enum EffectContext
{
    Game,
    Shop,
    Both
}

public abstract class EffectDefinition : ScriptableObject
{
    public int ArcanaNumber;
    public string Name;
    [TextArea(5, 8)]
    public string Description;
    public Sprite CardSprite;
    public EffectContext EffectContext;
}
