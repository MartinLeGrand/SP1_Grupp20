using System;
using UnityEngine;
using UnityEngine.Serialization;

[Flags]
public enum EffectContext
{
    None = 0,
    Game = 1,
    Shop = 2,
    Both = Game | Shop
}

public enum EffectScope
{
    Self,
    AllDice
}

// base class for effects, effects inherit and implement a bunch of googoogaga from here
public abstract class EffectDefinition : ScriptableObject
{
    public int ArcanaNumber;
    public string Name;
    [FormerlySerializedAs("Description")] [TextArea(5, 8)]
    public string MagnifyingGlassTooltip;
    [TextArea(5, 8)]
    public string LoreTooltip;
    public Sprite CardSprite;
    public EffectContext EffectContext;
    public EffectScope EffectScope;
    public int Price;
}